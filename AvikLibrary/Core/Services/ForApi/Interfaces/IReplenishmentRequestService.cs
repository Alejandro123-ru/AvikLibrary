using AvikLibrary.Api.v1.dto.Replenishment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IReplenishmentRequestService
    {
        Task<List<GetReplenishmentRequestResponse>> GetAllRequests(int? teacherId, bool librarian);
        Task<GetReplenishmentRequestResponse> CreateRequest(int teacherId, CreateReplenishmentRequest dto);
        Task ReviewRequest(int id);
    }
}
