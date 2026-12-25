using AvikLibrary.Api.v1.dto.Reservation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IReservationService
    {
        Task<GetReservationResponse> CreateReservation(CreateReservation dto);
        Task<List<GetReservationResponse>> GetActiveReservationsByReader(int readerId);
        Task CancelExpiredReservations();
    }
}
