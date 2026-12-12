using System.Data;
using System.Net.WebSockets;
using AvikLibrary.Api.v1.dto;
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

        private readonly int expireDays;

        public AuthService(AppDbContext context, ITokenService tokenService, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _config = configuration;
            _logger = logger;

            if (!int.TryParse(_config["JWT:RefreshTokenExpireDays"], out expireDays)) expireDays = 7;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            //Тут будет логика валидации данных

            //Тут будет логика поиска роли и id пользователя

            //return _tokenService.GenerateToken(userId, role);

            throw new NotImplementedException();
        }

        public async Task<RefreshResponse> RefreshAsync(RefreshRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken)) throw new ApiException("Токен не был получен", 400);
            var existingRefresh = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == request.RefreshToken);
            if (existingRefresh is null) throw new ApiException("Токен не найден", 404);
            if (existingRefresh.ExpiryDate < DateTime.UtcNow) throw new ApiException("Токен истек", 401);
            if (existingRefresh.IsRevoked) throw new ApiException("Токен отозван", 401);

            existingRefresh.IsRevoked = true;
            _context.Update(existingRefresh);

            //Тут будет логка получения id и роли пользователя
            //var newToken = _tokenService.GenerateToken(userId, role);

            //RefreshToken newRefresh = new()
            //{
            //    IsRevoked = false,
            //    CreatedAt = DateTime.UtcNow,
            //    ExpiryDate = DateTime.UtcNow.AddDays(expireDays),
            //    Token = newToken,
            //    UserId = userId
            //};
            //_context.Add(newRefresh);
            //await _context.SaveChangesAsync();

            throw new NotImplementedException();
        }
    }
}
