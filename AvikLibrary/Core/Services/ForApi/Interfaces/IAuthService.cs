using AvikLibrary.Api.v1.dto.Auth;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);

        Task LogoutAsync(LogoutRequest request);

        Task<RefreshResponse> RefreshAsync(RefreshRequest request);
    }
}
