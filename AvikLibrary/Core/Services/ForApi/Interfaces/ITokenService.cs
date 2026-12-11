namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface ITokenService
    {
        Task<(string AccessToken, string RefreshToken)> GenerateToken(string userId, string Role);
    }
}
