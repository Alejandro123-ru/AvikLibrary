using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AvikLibrary.Api.v1.dto.Auth;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly int expireDays;

        public AuthService(AppDbContext context, ITokenService tokenService, IConfiguration configuration, ILogger<AuthService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _tokenService = tokenService;
            _config = configuration;
            _logger = logger; 
            _httpContextAccessor = httpContextAccessor;

            if (!int.TryParse(_config["JWT:RefreshTokenExpireDays"], out expireDays)) expireDays = 7;
           
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Login))
                throw new ApiException("Логин не указан", 400);
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ApiException("Пароль не указан", 400);

            var user = await _context.Users
                .Include(u => u.Reader)
                .FirstOrDefaultAsync(u => u.Login == request.Login);

            if (user == null)
                throw new ApiException("Пользователь не найден", 401);

            // ВНИМАНИЕ: для разработки пароли хранятся открытым текстом (hash_ivanov и т.п.).
            // В продакшене заменить на BCrypt/ASP.NET Identity.
            if (user.PasswordHash != request.Password)
                throw new ApiException("Неверный пароль", 401);

            var (accessToken, refreshToken) = await _tokenService.GenerateToken(user.Id, user.Role);

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task LogoutAsync(LogoutRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.RefreshToken))
                return;

            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == request.RefreshToken);

            // Токен не найден или уже отозван — не ошибка. Клиент всё равно "вышел".
            if (token is null || token.IsRevoked)
                return;

            token.IsRevoked = true;
            _context.RefreshTokens.Update(token);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Refresh-токен пользователя {UserId} отозван при выходе", token.UserId);
        }

        public async Task<RefreshResponse> RefreshAsync(RefreshRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                throw new ApiException("Токен не был передан", 400);

            var existingRefresh = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == request.RefreshToken);

            if (existingRefresh is null)
                throw new ApiException("Токен не найден", 404);
            if (existingRefresh.ExpiryDate < DateTime.UtcNow)
                throw new ApiException("Токен истек", 401);
            if (existingRefresh.IsRevoked)
                throw new ApiException("Токен отозван", 401);

            existingRefresh.IsRevoked = true;
            _context.Update(existingRefresh);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == existingRefresh.UserId)
                ?? throw new ApiException("Пользователь не найден", 404);

            var (accessToken, newRefreshToken) = await _tokenService.GenerateToken(user.Id, user.Role);

            return new RefreshResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
}
