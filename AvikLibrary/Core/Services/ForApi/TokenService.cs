using System.Security.Claims;
using System.Security.Cryptography;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Models;

namespace AvikLibrary.Core.Services.ForApi
{
    public class TokenService : ITokenService
    {
        //private readonly 
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;
        private readonly ILogger<ITokenService> _logger;

        private string Key;
        private int AccessTokenExpireMinutes = 300;
        private int RefreshTokenExpireDays = 7;

        public TokenService(IConfiguration configuration, AppDbContext context, ILogger<ITokenService> logger)
        {
            _config = configuration;
            _logger = logger;
            _context = context;
            if (string.IsNullOrEmpty(_config["Jwt:Key"]))
            {
                var ex = new ConfigurationException("Значение секции Jwt:Key пустое или равно null");
                _logger.LogCritical("Секция {Jwt:Key} не была указана", ex.Message);
            }
                    
            Key = _config["Jwt:Key"]!; //До сюда управление не дойдет
            int.TryParse(_config["Jwt:AccessTokenExpireMinutes"], out AccessTokenExpireMinutes);
            int.TryParse(_config["Jwt:RefreshTokenExpireDays"], out RefreshTokenExpireDays);

        }

        public async Task<(string AccessToken, string RefreshToken)> GenerateToken(string userId, string Role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var accessToken = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "",
                audience: _config["Jwt:Audience"] ?? "",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(AccessTokenExpireMinutes),
                signingCredentials: creds);



            var accessTokenString = new JwtSecurityTokenHandler().WriteToken(accessToken);

            var refreshTokenString = Guid.NewGuid().ToString();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenString,
                UserId = int.Parse(userId),
                ExpiryDate = DateTime.UtcNow.AddDays(RefreshTokenExpireDays),
                IsRevoked = false
            };
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
            return (accessTokenString, refreshTokenString);
        }
    }
}
