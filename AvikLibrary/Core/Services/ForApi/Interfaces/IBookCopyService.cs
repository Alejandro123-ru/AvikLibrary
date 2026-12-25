using AvikLibrary.Api.v1.dto.BookCopy;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IBookCopyService
    {
        Task<List<GetBookCopyResponse>> GetAllCopies();
        Task<GetBookCopyResponse?> GetCopyById(int id);
        Task CreateCopy(CreateBookCopy dto);
        Task CreateCopiesBatch(CreateBookCopiesBatch dto);
        Task UpdateCopyStatus(int id, UpdateBookCopyStatus dto);
        Task DeleteCopy(int id);
    }
}