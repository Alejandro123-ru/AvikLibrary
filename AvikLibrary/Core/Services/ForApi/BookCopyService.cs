using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class BookCopyService : IBookCopyService
    {
        private readonly AppDbContext _db;

        public BookCopyService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<GetBookCopyResponse>> GetAllCopies()
        {
            return await _db.BookCopies
                .Include(c => c.Book)
                .Select(c => new GetBookCopyResponse
                {
                    Id = c.Id,
                    BookId = c.BookId,
                    InventoryNumber = c.InventoryNumber,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    Book = c.Book != null ? new GetBookResponse
                    {
                        Isbn = c.Book.Isbn,
                        Title = c.Book.Title,
                        Description = c.Book.Description,
                        AuthorName = c.Book.Author == null ? "" : c.Book.Author.FullName,
                        Publisher = c.Book.Publisher,
                        PublishYear = c.Book.PublishYear,
                        Ubc = c.Book.UbcBkb ?? ""
                    } : null
                })
                .ToListAsync();
        }

        public async Task<GetBookCopyResponse?> GetCopyById(int id)
        {
            var c = await _db.BookCopies.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == id);
            if (c == null) return null;
            return new GetBookCopyResponse
            {
                Id = c.Id,
                BookId = c.BookId,
                InventoryNumber = c.InventoryNumber,
                Status = c.Status,
                CreatedAt = c.CreatedAt,
                Book = c.Book != null ? new GetBookResponse
                {
                    Isbn = c.Book.Isbn,
                    Title = c.Book.Title,
                    Description = c.Book.Description,
                    AuthorName = c.Book.Author?.FullName ?? "",
                    Publisher = c.Book.Publisher,
                    PublishYear = c.Book.PublishYear,
                    Ubc = c.Book.UbcBkb ?? ""
                } : null
            };
        }

        public async Task CreateCopy(CreateBookCopy dto)
        {
            var book = await _db.Books.FindAsync(dto.BookId);
            if (book == null)
                throw new AvikLibrary.Core.Middleware.ApiException("Книга не найдена", 404);

            var copy = new AvikLibrary.Core.Models.BookCopy
            {
                BookId = dto.BookId,
                InventoryNumber = dto.InventoryNumber,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };
            _db.BookCopies.Add(copy);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateCopyStatus(int id, UpdateBookCopyStatus dto)
        {
            var copy = await _db.BookCopies.FindAsync(id);
            if (copy == null)
                throw new AvikLibrary.Core.Middleware.ApiException("Экземпляр не найден", 404);

            copy.Status = dto.Status;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCopy(int id)
        {
            var copy = await _db.BookCopies.FindAsync(id);
            if (copy == null)
                throw new AvikLibrary.Core.Middleware.ApiException("Экземпляр не найден", 404);

            _db.BookCopies.Remove(copy);
            await _db.SaveChangesAsync();
        }
    }
}