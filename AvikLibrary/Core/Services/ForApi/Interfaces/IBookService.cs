using AvikLibrary.Api.v1.dto.Book;
using static AvikLibrary.Api.v1.dto.Pagination;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<GetBookResponse>> GetAllBooks(int page, int pageSize, string? search);
        Task<GetBookResponse> GetBookById(int id);

        Task<GetBookResponse> CreateBook(CreateBook dto);
        Task<GetBookResponse> UpdateBook(int id, UpdateBook dto);
        Task DeleteBook(int id);

    }
}
