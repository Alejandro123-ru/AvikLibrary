using AvikLibrary.Api.v1.dto;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Services.ForApi.Interfaces;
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

        public async Task<GetBookResponse> GetBook(int id)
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



    }
}
