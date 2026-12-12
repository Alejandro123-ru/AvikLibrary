using System.Text.RegularExpressions;
using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using Microsoft.AspNetCore.Http.HttpResults;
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
            int total = await query.CountAsync();
            query = query.Skip((page - 1) * pageSize).Take(pageSize);
            var items = await query.OrderBy(b => b.Isbn).Select(b => new GetBookResponse
            {
                Isbn = b.Isbn,
                Title = b.Title,
                Description = b.Description,
                AuthorName = b.Author.FullName,
                Publisher = b.Publisher,
                PublishYear = b.PublishYear,
                Ubc = b.UbcBkb
            }).ToListAsync();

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
            var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (existingBook is null) throw new ApiException("Книга не найдена", 404);
            var b = existingBook;

            return new GetBookResponse()
            {
                Isbn = b.Isbn,
                Title = b.Title,
                Description = b.Description,
                AuthorName = b.Author.FullName,
                Publisher = b.Publisher,
                PublishYear = b.PublishYear,
                Ubc = b.UbcBkb
            };
        }

        public async Task CreateBook(CreateBook dto)
        {
            Validator.NotNull("dto", dto);

            Validator.IsbnField("ISBN", dto.Isbn);
            Validator.StringField("Название", dto.Title, length: 200, minLength: 1);
            Validator.OptionalStringField("Описание", dto.Description, length: 2000);
            Validator.PositiveIntField("AuthorId", dto.AuthorId);
            Validator.StringField("Издательство", dto.Publisher, length: 150);
            Validator.YearField("Год публикации", dto.PublishYear);
            Validator.OptionalStringField("УДК/ББК", dto.UbcBkb, length: 50);

            if (!await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId))
                throw new ApiException("Автор не найден", 400);

            if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn))
                throw new ApiException($"Книга с ISBN {dto.Isbn} уже существует", 409);

            Book book = new Book()
            {
                Isbn = dto.Isbn,
                Title = dto.Title,
                Description = dto.Description,
                AuthorId = dto.AuthorId,
                Publisher = dto.Publisher,
                PublishYear = dto.PublishYear,
                UbcBkb = dto.UbcBkb
            };

            _context.Books.Add(book);
            var result = await _context.SaveChangesAsync();
            if (result == 0) throw new ApiException("Не удалось сохранить данные", 500);
        }

        public async Task UpdateBook(int id, UpdateBook dto)
        {
            Validator.NotNull("dto", dto);
            Validator.PositiveIntField("Id", id);

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
                throw new ApiException($"Книга с Id={id} не найдена", 404);

            Validator.IsbnField("ISBN", dto.Isbn);
            Validator.StringField("Название", dto.Title, length: 200, minLength: 1);
            Validator.OptionalStringField("Описание", dto.Description, length: 2000);
            Validator.PositiveIntField("AuthorId", dto.AuthorId);
            Validator.StringField("Издательство", dto.Publisher, length: 150);
            Validator.YearField("Год публикации", dto.PublishYear);
            Validator.OptionalStringField("УДК/ББК", dto.UbcBkb, length: 50);

            if (!await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId))
                throw new ApiException("Автор не найден", 400);

            var isbnTaken = await _context.Books
                .AnyAsync(b => b.Isbn == dto.Isbn && b.Id != id);
            if (isbnTaken)
                throw new ApiException($"Книга с ISBN {dto.Isbn} уже существует", 409);

            book.Isbn = dto.Isbn.Trim();
            book.Title = dto.Title.Trim();
            book.Description = dto.Description?.Trim() ?? "";
            book.AuthorId = dto.AuthorId;
            book.Publisher = dto.Publisher.Trim();
            book.PublishYear = dto.PublishYear;
            book.UbcBkb = dto.UbcBkb?.Trim() ?? "";

            var result = await _context.SaveChangesAsync();
            if (result == 0) throw new ApiException("Не удалось сохранить данные", 500);
        }

        public async Task DeleteBook(int id)
        {
            Validator.PositiveIntField("Id", id);

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
                throw new ApiException($"Книга с Id={id} не найдена", 404);

            _context.Books.Remove(book);
            var result = await _context.SaveChangesAsync();
            if (result == 0) throw new ApiException("Не удалось сохранить данные", 500);
        }
    }
}
