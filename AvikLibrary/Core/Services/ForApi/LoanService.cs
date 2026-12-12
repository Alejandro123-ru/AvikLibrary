using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Api.v1.dto.Loan;
using AvikLibrary.Api.v1.dto.Reader;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Middleware;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class LoanService : ILoanService
    {
        private readonly AppDbContext _db;

        public LoanService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<GetLoanResponse>> GetAllLoans(int page, int pageSize, int? readerId, bool? overdueOnly)
        {
            var query = _db.Loans
                .Include(l => l.Copy)
                    .ThenInclude(c => c.Book)
                .Include(l => l.Reader)
                .AsQueryable();

            if (readerId.HasValue)
                query = query.Where(l => l.ReaderId == readerId.Value);

            if (overdueOnly == true)
                query = query.Where(l => l.ReturnDate == null && l.DueDate < DateTime.UtcNow.Date);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new GetLoanResponse
                {
                    Id = l.Id,
                    CopyId = l.CopyId,
                    ReaderId = l.ReaderId,
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    ReturnDate = l.ReturnDate,
                    LibrarianId = l.LibrarianId,
                    FineAmount = CalculateFine(l),
                    Copy = l.Copy != null ? new GetBookCopyResponse
                    {
                        Id = l.Copy.Id,
                        BookId = l.Copy.BookId,
                        InventoryNumber = l.Copy.InventoryNumber,
                        Status = l.Copy.Status,
                        CreatedAt = l.Copy.CreatedAt,
                        Book = l.Copy.Book != null ? new GetBookResponse
                        {
                            Isbn = l.Copy.Book.Isbn,
                            Title = l.Copy.Book.Title,
                            Description = l.Copy.Book.Description,
                            AuthorName = l.Copy.Book.Author == null ? "" : l.Copy.Book.Author.FullName,
                            Publisher = l.Copy.Book.Publisher,
                            PublishYear = l.Copy.Book.PublishYear,
                            Ubc = l.Copy.Book.UbcBkb ?? ""
                        } : null
                    } : null,
                    Reader = l.Reader != null ? new GetReaderResponse
                    {
                        Id = l.Reader.Id,
                        TicketNumber = l.Reader.TicketNumber,
                        FullName = l.Reader.FullName,
                        Category = l.Reader.Category,
                        GroupId = l.Reader.GroupId,
                        Phone = l.Reader.Phone,
                        Email = l.Reader.Email,
                        RegisteredAt = l.Reader.RegisteredAt,
                        IsActive = l.Reader.IsActive
                    } : null
                })
                .ToListAsync();
        }

        public async Task<GetLoanResponse?> GetLoanById(int id)
        {
            var l = await _db.Loans
                .Include(l => l.Copy).ThenInclude(c => c.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (l == null) return null;

            return new GetLoanResponse
            {
                Id = l.Id,
                CopyId = l.CopyId,
                ReaderId = l.ReaderId,
                LoanDate = l.LoanDate,
                DueDate = l.DueDate,
                ReturnDate = l.ReturnDate,
                LibrarianId = l.LibrarianId,
                FineAmount = CalculateFine(l),
                Copy = l.Copy != null ? new GetBookCopyResponse
                {
                    Id = l.Copy.Id,
                    BookId = l.Copy.BookId,
                    InventoryNumber = l.Copy.InventoryNumber,
                    Status = l.Copy.Status,
                    CreatedAt = l.Copy.CreatedAt,
                    Book = l.Copy.Book != null ? new GetBookResponse
                    {
                        Isbn = l.Copy.Book.Isbn,
                        Title = l.Copy.Book.Title,
                        Description = l.Copy.Book.Description,
                        AuthorName = l.Copy.Book.Author == null ? "" : l.Copy.Book.Author.FullName,
                        Publisher = l.Copy.Book.Publisher,
                        PublishYear = l.Copy.Book.PublishYear,
                        Ubc = l.Copy.Book.UbcBkb ?? ""
                    } : null
                } : null,
                Reader = l.Reader != null ? new GetReaderResponse
                {
                    Id = l.Reader.Id,
                    TicketNumber = l.Reader.TicketNumber,
                    FullName = l.Reader.FullName,
                    Category = l.Reader.Category,
                    GroupId = l.Reader.GroupId,
                    Phone = l.Reader.Phone,
                    Email = l.Reader.Email,
                    RegisteredAt = l.Reader.RegisteredAt,
                    IsActive = l.Reader.IsActive
                } : null
            };
        }

        public async Task CreateLoan(CreateLoan dto)
        {
            var copy = await _db.BookCopies.FindAsync(dto.CopyId);
            if (copy == null)
                throw new ApiException("Экземпляр книги не найден", 404);
            if (copy.Status != BookCopyStatus.Available)
                throw new ApiException("Экземпляр книги уже выдан или недоступен", 400);

            // Защита от двойной выдачи: у экземпляра не должно быть активной (не возвращённой) выдачи
            var hasActiveLoan = await _db.Loans
                .AnyAsync(l => l.CopyId == dto.CopyId && l.ReturnDate == null);
            if (hasActiveLoan)
                throw new ApiException("Экземпляр уже выдан другому читателю и не возвращён", 400);

            var reader = await _db.Readers.FindAsync(dto.ReaderId);
            if (reader == null)
                throw new ApiException("Читатель не найден", 404);
            if (!reader.IsActive)
                throw new ApiException("Читатель неактивен", 400);

            var loan = new AvikLibrary.Core.Models.Loan
            {
                CopyId = dto.CopyId,
                ReaderId = dto.ReaderId,
                LoanDate = DateTime.UtcNow.Date,
                DueDate = dto.DueDate,
                ReturnDate = null,
                LibrarianId = null
            };
            _db.Loans.Add(loan);

            copy.Status = BookCopyStatus.Loaned;
            await _db.SaveChangesAsync();
        }

        public async Task ReturnLoan(ReturnLoan dto)
        {
            var loan = await _db.Loans.Include(l => l.Copy).FirstOrDefaultAsync(l => l.Id == dto.LoanId);
            if (loan == null)
                throw new ApiException("Выдача не найдена", 404);
            if (loan.ReturnDate != null)
                throw new ApiException("Книга уже возвращена", 400);

            loan.ReturnDate = dto.ReturnDate ?? DateTime.UtcNow.Date;

            if (loan.Copy != null)
                loan.Copy.Status = BookCopyStatus.Available;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteLoan(int id)
        {
            var loan = await _db.Loans.Include(l => l.Copy).FirstOrDefaultAsync(l => l.Id == id);
            if (loan == null)
                throw new ApiException("Выдача не найдена", 404);

            // Освобождаем экземпляр, если выдача ещё активна (книга не возвращена)
            if (loan.ReturnDate == null && loan.Copy != null)
                loan.Copy.Status = BookCopyStatus.Available;

            _db.Loans.Remove(loan);
            await _db.SaveChangesAsync();
        }

        private static decimal? CalculateFine(AvikLibrary.Core.Models.Loan loan)
        {
            if (loan.ReturnDate != null && loan.ReturnDate <= loan.DueDate)
                return 0;

            var endDate = loan.ReturnDate ?? DateTime.UtcNow.Date;
            if (endDate <= loan.DueDate)
                return 0;

            var overdueDays = (endDate - loan.DueDate).Days;
            if (overdueDays <= 0)
                return 0;

            var finePerDay = 10.00m; // хардкод штрафа за день просрочки (одинаковый для всех книг)
            return finePerDay * overdueDays;
        }
    }
}