using AvikLibrary.Api.v1.dto;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);

        Task<RefreshResponse> RefreshAsync(RefreshRequest request);
    }
}
