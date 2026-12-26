using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using Microsoft.EntityFrameworkCore;
using static AvikLibrary.Api.v1.dto.Pagination;

namespace AvikLibrary.Core.Services.ForApi
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<GetBookResponse>> GetAllBooks(int page, int pageSize, string? search)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(term) ||
                    b.Author.FullName.ToLower().Contains(term) ||
                    (b.Description != null && b.Description.ToLower().Contains(term)));
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(b => b.Isbn)            // сортировка ДО пагинации
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new GetBookResponse
                {
                    Id = b.Id,
                    Isbn = b.Isbn,
                    Title = b.Title,
                    Description = b.Description,
                    AuthorName = b.Author.FullName,
                    Publisher = b.Publisher,
                    PublishYear = b.PublishYear,
                    Ubc = b.UbcBkb
                })
                .ToListAsync();

            return new PagedResult<GetBookResponse>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<GetBookResponse> GetBookById(int id)
        {
            var book = await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book is null)
                throw new ApiException("Книга не найдена", 404);

            return MapToResponse(book);
        }

        public async Task<GetBookResponse> CreateBook(CreateBook dto)
        {
            Validator.NotNull("dto", dto);

            // Если передано имя нового автора, создаём его в БД
            int authorId;
            if (!string.IsNullOrWhiteSpace(dto.AuthorName))
            {
                var newAuthor = new Author
                {
                    FullName = dto.AuthorName.Trim()
                };
                _context.Authors.Add(newAuthor);
                await _context.SaveChangesAsync(); // нужно получить newAuthor.Id
                authorId = newAuthor.Id;
            }
            else
            {
                // Автор должен быть выбран из существующих
                if (!dto.AuthorId.HasValue || dto.AuthorId.Value <= 0)
                    throw new ApiException("Автор не выбран", 400);

                authorId = dto.AuthorId.Value;
                ValidateBookFields(dto.Isbn, dto.Title, dto.Description, authorId, dto.Publisher, dto.PublishYear, dto.UbcBkb);

                var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == authorId)
                             ?? throw new ApiException("Автор не найден", 400);
            }

            ValidateCreateBookQuantity(dto);
            ValidatePhysicalCondition(dto.PhysicalCondition);

            if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn))
                throw new ApiException($"Книга с ISBN {dto.Isbn} уже существует", 409);

            var book = new Book
            {
                Isbn = dto.Isbn.Trim(),
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim() ?? "",
                AuthorId = authorId,
                Publisher = dto.Publisher.Trim(),
                PublishYear = dto.PublishYear,
                UbcBkb = dto.UbcBkb?.Trim() ?? "",
                CreatedAt = DateTime.UtcNow
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync(); // нужно получить book.Id

            // Генерируем инвентарные номера для всех копий
            var maxInv = await _context.BookCopies.MaxAsync(c => (int?)c.InventoryNumber) ?? 0;

            var condition = ParsePhysicalCondition(dto.PhysicalCondition);

            for (int i = 1; i <= dto.Quantity; i++)
            {
                var copy = new BookCopy
                {
                    BookId = book.Id,
                    InventoryNumber = maxInv + i,
                    Status = BookCopyStatus.Available,
                    PhysicalCondition = condition,
                    CreatedAt = DateTime.UtcNow
                };
                _context.BookCopies.Add(copy);
            }

            await _context.SaveChangesAsync();

            // Загружаем автора для ответа
            var bookWithAuthor = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == book.Id)
                ?? throw new ApiException("Книга не найдена после создания", 500);

            return MapToResponse(bookWithAuthor);
        }

        public async Task<GetBookResponse> UpdateBook(int id, UpdateBook dto)
        {
            Validator.NotNull("dto", dto);
            Validator.PositiveIntField("Id", id);
            ValidateBookFields(dto.Isbn, dto.Title, dto.Description, dto.AuthorId, dto.Publisher, dto.PublishYear, dto.UbcBkb);

            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id)
                ?? throw new ApiException($"Книга с Id={id} не найдена", 404);

            if (!await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId))
                throw new ApiException("Автор не найден", 400);

            if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn && b.Id != id))
                throw new ApiException($"Книга с ISBN {dto.Isbn} уже существует", 409);

            book.Isbn = dto.Isbn.Trim();
            book.Title = dto.Title.Trim();
            book.Description = dto.Description?.Trim() ?? "";
            book.AuthorId = dto.AuthorId;
            book.Publisher = dto.Publisher.Trim();
            book.PublishYear = dto.PublishYear;
            book.UbcBkb = dto.UbcBkb?.Trim() ?? "";

            await _context.SaveChangesAsync();
            return MapToResponse(book);
        }

        public async Task DeleteBook(int id)
        {
            Validator.PositiveIntField("Id", id);

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id)
                        ?? throw new ApiException($"Книга с Id={id} не найдена", 404);

            var hasActiveLoan = await _context.Loans
                .AnyAsync(l => l.Copy.BookId == id && l.ReturnDate == null);
            if (hasActiveLoan)
                throw new ApiException("Нельзя удалить книгу: у неё есть активные выдачи", 400);

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        private static void ValidateBookFields(
            string isbn, string title, string? description, int authorId,
            string publisher, int publishYear, string? ubc)
        {
            Validator.IsbnField("ISBN", isbn);
            Validator.StringField("Название", title, length: 200, minLength: 1);
            Validator.OptionalStringField("Описание", description, length: 2000);
            Validator.PositiveIntField("AuthorId", authorId);
            Validator.StringField("Издательство", publisher, length: 150);
            Validator.YearField("Год публикации", publishYear);
            Validator.OptionalStringField("УДК/ББК", ubc, length: 50);
        }

        private static void ValidateCreateBookQuantity(CreateBook dto)
        {
            if (dto.Quantity < 1)
                throw new ApiException("Количество экземпляров должно быть не менее 1", 400);
            if (dto.Quantity > 1000)
                throw new ApiException("Количество экземпляров не может превышать 1000", 400);
        }

        private static void ValidatePhysicalCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
                throw new ApiException("Физическое состояние не указано", 400);

            var valid = new[] { "New", "Good", "Poor", "Новая", "Хорошее", "Плохое" };
            if (!valid.Contains(condition, StringComparer.OrdinalIgnoreCase))
                throw new ApiException($"Физическое состояние должно быть одним из: {string.Join(", ", valid)}", 400);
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

        private static GetBookResponse MapToResponse(Book b) => new()
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Description = b.Description ?? "",
            AuthorName = b.Author?.FullName ?? "",
            Publisher = b.Publisher,
            PublishYear = b.PublishYear,
            Ubc = b.UbcBkb ?? ""
        };
    }
}