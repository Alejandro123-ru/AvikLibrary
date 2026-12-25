using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace AvikLibrary.Tests;

public class TokenServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly Mock<ILogger<TokenService>> _loggerMock;
    private readonly TokenService _service;

    public TokenServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _config = TestDbContextHelper.CreateTestConfiguration();
        _loggerMock = new Mock<ILogger<TokenService>>();
        _service = new TokenService(_config, _context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GenerateToken_CreatesValidAccessToken()
    {
        // Act
        var (accessToken, refreshToken) = await _service.GenerateToken(1, UserRole.Librarian);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(accessToken));
        Assert.False(string.IsNullOrWhiteSpace(refreshToken));

        // Validate JWT token structure
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(accessToken);

        var nameIdClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        var roleClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

        Assert.NotNull(nameIdClaim);
        Assert.Equal("1", nameIdClaim.Value);
        Assert.NotNull(roleClaim);
        Assert.Equal("0", roleClaim.Value); // Librarian = 0
    }

    [Fact]
    public async Task GenerateToken_CreatesValidRefreshToken()
    {
        // Act
        var (_, refreshToken) = await _service.GenerateToken(1, UserRole.Student);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(refreshToken));
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        Assert.NotNull(token);
        Assert.Equal(1, token.UserId);
        Assert.False(token.IsRevoked);
    }

    [Fact]
    public async Task GenerateToken_StoresRefreshTokenWithExpiry()
    {
        // Act
        var (_, refreshToken) = await _service.GenerateToken(1, UserRole.Teacher);

        // Assert
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        Assert.NotNull(token);
        Assert.True(token.ExpiryDate > DateTime.UtcNow);
        Assert.True(token.ExpiryDate <= DateTime.UtcNow.AddDays(8));
    }

    [Fact]
    public void Constructor_Throws_WhenJwtKeyMissing()
    {
        // Arrange
        var dict = new Dictionary<string, string?>
        {
            // No JWT:Key
        };
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(dict!)
            .Build();

        // Act & Assert
        var ex = Assert.Throws<ConfigurationException>(() =>
            new TokenService(config, _context, _loggerMock.Object));
        Assert.Contains("Jwt:Key", ex.Message);
    }

    [Fact]
    public async Task GenerateToken_RoleStudent_Is1()
    {
        // Act
        var (accessToken, _) = await _service.GenerateToken(1, UserRole.Student);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(accessToken);
        var roleClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.Equal("1", roleClaim.Value);
    }

    [Fact]
    public async Task GenerateToken_RoleTeacher_Is2()
    {
        // Act
        var (accessToken, _) = await _service.GenerateToken(1, UserRole.Teacher);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(accessToken);
        var roleClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.Equal("2", roleClaim.Value);
    }
}
