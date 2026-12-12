using AvikLibrary.Api.v1.dto.Reader;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IReaderService
    {
        Task<List<GetReaderResponse>> GetAllReaders();
        Task<GetReaderResponse?> GetReaderById(int id);
        Task CreateReader(CreateReader dto);
        Task UpdateReader(int id, UpdateReader dto);
        Task DeleteReader(int id);
    }
}