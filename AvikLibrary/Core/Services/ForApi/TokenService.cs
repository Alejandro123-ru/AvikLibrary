using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace AvikLibrary.Core.Services.ForApi
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        private readonly ILogger<TokenService> _logger;

        private string _key;
        private int _accessTokenExpireMinutes = 300;
        private int _refreshTokenExpireDays = 7;

        public TokenService(IConfiguration configuration, AppDbContext context, ILogger<TokenService> logger)
        {
            _config = configuration;
            _logger = logger;
            _context = context;

            var key = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(key))
            {
                var ex = new ConfigurationException("Значение секции Jwt:Key пустое или равно null");
                _logger.LogCritical(ex, "Секция {Jwt:Key} не была указана");
                throw ex;
            }

            _key = key;
            int.TryParse(_config["Jwt:AccessTokenExpireMinutes"], out _accessTokenExpireMinutes);
            int.TryParse(_config["Jwt:RefreshTokenExpireDays"], out _refreshTokenExpireDays);
        }

        public async Task<(string AccessToken, string RefreshToken)> GenerateToken(int userId, UserRole role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Role, ((int)role).ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var accessToken = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "",
                audience: _config["Jwt:Audience"] ?? "",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenExpireMinutes),
                signingCredentials: creds);

            var accessTokenString = new JwtSecurityTokenHandler().WriteToken(accessToken);

            var refreshTokenString = Guid.NewGuid().ToString();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                UserId = userId,
                ExpiryDate = DateTime.UtcNow.AddDays(_refreshTokenExpireDays),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return (accessTokenString, refreshTokenString);
        }
    }
}
