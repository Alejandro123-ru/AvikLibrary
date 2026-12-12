using AvikLibrary.Core.Models;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface ITokenService
    {
        Task<(string AccessToken, string RefreshToken)> GenerateToken(int userId, UserRole role);
    }
}
