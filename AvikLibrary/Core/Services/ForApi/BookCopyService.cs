using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;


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
                .Select(c => MapToResponse(c))
                .ToListAsync();
        }

        public async Task<GetBookCopyResponse?> GetCopyById(int id)
        {
            var c = await _db.BookCopies.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == id);
            if (c == null) return null;
            return MapToResponse(c);
        }

        public async Task CreateCopy(CreateBookCopy dto)
        {
            var book = await _db.Books.FindAsync(dto.BookId);
            if (book == null)
                throw new ApiException("Книга не найдена", 404);

            var copy = new BookCopy
            {
                BookId = dto.BookId,
                InventoryNumber = dto.InventoryNumber,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };
            _db.BookCopies.Add(copy);
            await _db.SaveChangesAsync();
        }

        public async Task CreateCopiesBatch(CreateBookCopiesBatch dto)
        {
            var book = await _db.Books.FindAsync(dto.BookId);
            if (book == null)
                throw new ApiException("Книга не найдена", 404);

            if (dto.Quantity < 1)
                throw new ApiException("Количество экземпляров должно быть не менее 1", 400);
            if (dto.Quantity > 1000)
                throw new ApiException("Количество экземпляров не может превышать 1000", 400);

            var condition = ParsePhysicalCondition(dto.PhysicalCondition);

            var maxInv = await _db.BookCopies.MaxAsync(c => (int?)c.InventoryNumber) ?? 0;

            for (int i = 1; i <= dto.Quantity; i++)
            {
                var copy = new BookCopy
                {
                    BookId = dto.BookId,
                    InventoryNumber = maxInv + i,
                    Status = BookCopyStatus.Available,
                    PhysicalCondition = condition,
                    CreatedAt = DateTime.UtcNow
                };
                _db.BookCopies.Add(copy);
            }

            await _db.SaveChangesAsync();
        }

        private static BookCopyCondition ParsePhysicalCondition(string condition)
        {
            return condition.Trim() switch
            {
                "New" or "Новая" => BookCopyCondition.New,
                "Good" or "Хорошее" => BookCopyCondition.Good,
                "Poor" or "Плохое" => BookCopyCondition.Poor,
                _ => throw new ApiException($"Неизвестное физическое состояние: {condition}", 400)
            };
        }

        public async Task UpdateCopyStatus(int id, UpdateBookCopyStatus dto)
        {
            var copy = await _db.BookCopies.FindAsync(id);
            if (copy == null)
                throw new ApiException("Экземпляр не найден", 404);

            copy.Status = dto.Status;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCopy(int id)
        {
            var copy = await _db.BookCopies.FindAsync(id);
            if (copy == null)
                throw new ApiException("Экземпляр не найден", 404);

            _db.BookCopies.Remove(copy);
            await _db.SaveChangesAsync();
        }

        private static GetBookCopyResponse MapToResponse(BookCopy c) => new()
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
    }
}