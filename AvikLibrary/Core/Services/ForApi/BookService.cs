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

        public async Task<PagedResult<GetBookResponse>> GetAllBooks(int page, int pageSize)
        {
            var query = _context.Books.AsNoTracking();
            var total = await query.CountAsync();

            var items = await query
                .OrderBy(b => b.Isbn)            // сортировка ДО пагинации
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new GetBookResponse
                {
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
            ValidateBookFields(dto.Isbn, dto.Title, dto.Description, dto.AuthorId, dto.Publisher, dto.PublishYear, dto.UbcBkb);

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == dto.AuthorId)
                         ?? throw new ApiException("Автор не найден", 400);

            if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn))
                throw new ApiException($"Книга с ISBN {dto.Isbn} уже существует", 409);

            var book = new Book
            {
                Isbn = dto.Isbn.Trim(),
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim() ?? "",
                AuthorId = dto.AuthorId,
                Author = author,                  // используем уже загруженного автора
                Publisher = dto.Publisher.Trim(),
                PublishYear = dto.PublishYear,
                UbcBkb = dto.UbcBkb?.Trim() ?? ""
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return MapToResponse(book);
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

        private static GetBookResponse MapToResponse(Book b) => new()
        {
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