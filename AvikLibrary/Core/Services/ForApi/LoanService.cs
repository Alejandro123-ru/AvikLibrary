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
        private readonly IConfiguration _config;
        private readonly decimal _finePerDay;

        public LoanService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
            if (!decimal.TryParse(_config["Fine:PerDay"], out _finePerDay))
                _finePerDay = 10.00m;
        }

        public async Task<List<GetLoanResponse>> GetAllLoans(
            int page,
            int pageSize,
            int? readerId,
            bool? overdueOnly)
        {
            var query = _db.Loans
                .Include(l => l.Copy)
                    .ThenInclude(c => c.Book)
                .Include(l => l.Reader)
                .AsQueryable();

            if (readerId.HasValue)
                query = query.Where(l => l.ReaderId == readerId.Value);

            if (overdueOnly == true)
            {
                query = query.Where(l =>
                    l.ReturnDate == null &&
                    l.DueDate < DateTime.UtcNow.Date);
            }

            var loans = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return loans
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<GetLoanResponse?> GetLoanById(int id)
        {
            var l = await _db.Loans
                .Include(l => l.Copy).ThenInclude(c => c.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (l == null) return null;

            return MapToResponse(l);
        }

        public async Task CreateLoan(CreateLoan dto)
        {
            var copy = await _db.BookCopies.FindAsync(dto.CopyId);
            if (copy == null)
                throw new ApiException("Экземпляр книги не найден", 404);
            if (copy.Status != BookCopyStatus.Available && copy.Status != BookCopyStatus.Reserved)
                throw new ApiException("Экземпляр книги недоступен для выдачи", 400);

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

            var wasReserved = copy.Status == BookCopyStatus.Reserved;
            copy.Status = BookCopyStatus.Loaned;

            // Если экземпляр был зарезервирован этим читателем — закрываем бронь и уменьшаем счётчик
            if (wasReserved)
            {
                var reservation = await _db.BookReservations
                    .FirstOrDefaultAsync(r => r.CopyId == dto.CopyId && r.ReaderId == dto.ReaderId && !r.IsPickedUp && !r.IsCancelled);
                if (reservation != null)
                {
                    reservation.IsPickedUp = true;
                    if (reader.ReservationCount > 0)
                        reader.ReservationCount--;
                }
            }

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

        private decimal? CalculateFine(Loan loan)
        {
            if (loan.ReturnDate != null && loan.ReturnDate <= loan.DueDate)
                return 0;

            var endDate = loan.ReturnDate ?? DateTime.UtcNow.Date;
            if (endDate <= loan.DueDate)
                return 0;

            var overdueDays = (endDate - loan.DueDate).Days;
            if (overdueDays <= 0)
                return 0;

            return _finePerDay * overdueDays;
        }

        private GetLoanResponse MapToResponse(Loan l) => new()
        {
            Id = l.Id,
            CopyId = l.CopyId,
            ReaderId = l.ReaderId,
            LoanDate = l.LoanDate,
            DueDate = l.DueDate,
            ReturnDate = l.ReturnDate,
            LibrarianId = l.LibrarianId,
            FineAmount = CalculateFine(l),
            Copy = l.Copy != null ? MapBookCopyToResponse(l.Copy) : null,
            Reader = l.Reader != null ? MapReaderToResponse(l.Reader) : null
        };

        private static GetBookCopyResponse MapBookCopyToResponse(BookCopy c) => new()
        {
            Id = c.Id,
            BookId = c.BookId,
            InventoryNumber = c.InventoryNumber,
            Status = c.Status,
            PhysicalCondition = c.PhysicalCondition,
            CreatedAt = c.CreatedAt,
            Book = c.Book != null ? MapBookToResponse(c.Book) : null
        };

        private static GetBookResponse MapBookToResponse(Book b) => new()
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Description = b.Description,
            AuthorName = b.Author?.FullName ?? "",
            Publisher = b.Publisher,
            PublishYear = b.PublishYear,
            Ubc = b.UbcBkb ?? ""
        };

        private static GetReaderResponse MapReaderToResponse(Reader r) => new()
        {
            Id = r.Id,
            TicketNumber = r.TicketNumber,
            FullName = r.FullName,
            Category = r.Category,
            GroupId = r.GroupId,
            Phone = r.Phone,
            Email = r.Email,
            RegisteredAt = r.RegisteredAt,
            IsActive = r.IsActive
        };
    }
}