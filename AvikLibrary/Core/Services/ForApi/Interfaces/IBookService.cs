using AvikLibrary.Api.v1.dto;
using static AvikLibrary.Api.v1.dto.Pagination;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<GetBookResponse>> GetAllBooks(int page, int pageSize);
        Task<GetBookResponse> GetBook(int id);

    }
}
