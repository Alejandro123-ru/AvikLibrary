using AvikLibrary.Api.v1.dto.Auth;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AvikLibrary.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly IConfiguration _config;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _tokenServiceMock = new Mock<ITokenService>();
        _config = TestDbContextHelper.CreateTestConfiguration();
        _loggerMock = new Mock<ILogger<AuthService>>();
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _service = new AuthService(_context, _tokenServiceMock.Object, _config, _loggerMock.Object, _httpContextAccessorMock.Object);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private User SeedUser(string login = "user@test.ru", string password = "password123", UserRole role = UserRole.Student, int? readerId = null)
    {
        var user = new User
        {
            Login = login,
            PasswordHash = password,
            FirstName = "Имя",
            LastName = "Фамилия",
            Role = role,
            ReaderId = readerId
        };
        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    #endregion

    [Fact]
    public async Task LoginAsync_ReturnsTokens_WhenCredentialsValid()
    {
        // Arrange
        var user = SeedUser("user@test.ru", "password123");
        _tokenServiceMock.Setup(t => t.GenerateToken(user.Id, user.Role))
            .ReturnsAsync(("access-token", "refresh-token"));

        var request = new LoginRequest { Login = "user@test.ru", Password = "password123" };

        // Act
        var result = await _service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal("refresh-token", result.RefreshToken);
        _tokenServiceMock.Verify(t => t.GenerateToken(user.Id, user.Role), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenLoginEmpty()
    {
        // Arrange
        var request = new LoginRequest { Login = "", Password = "password123" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.LoginAsync(request));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("Логин не указан", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenPasswordEmpty()
    {
        // Arrange
        var request = new LoginRequest { Login = "user@test.ru", Password = "" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.LoginAsync(request));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("Пароль не указан", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenUserNotFound()
    {
        // Arrange
        var request = new LoginRequest { Login = "nonexistent@test.ru", Password = "password123" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.LoginAsync(request));
        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("Пользователь не найден", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenPasswordInvalid()
    {
        // Arrange
        SeedUser("user@test.ru", "correctpassword");
        var request = new LoginRequest { Login = "user@test.ru", Password = "wrongpassword" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.LoginAsync(request));
        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("Неверный пароль", ex.Message);
    }

    [Fact]
    public async Task LogoutAsync_RevokesToken_WhenValid()
    {
        // Arrange
        var user = SeedUser();
        var refreshToken = new RefreshToken
        {
            Token = "valid-token",
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(refreshToken);
        _context.SaveChanges();

        var request = new LogoutRequest { RefreshToken = "valid-token" };

        // Act
        await _service.LogoutAsync(request);

        // Assert
        var token = await _context.RefreshTokens.FindAsync(refreshToken.Id);
        Assert.True(token.IsRevoked);
    }

    [Fact]
    public async Task LogoutAsync_DoesNotThrow_WhenTokenNotFound()
    {
        // Arrange
        var request = new LogoutRequest { RefreshToken = "nonexistent" };

        // Act - should not throw
        await _service.LogoutAsync(request);
        Assert.True(true);
    }

    [Fact]
    public async Task LogoutAsync_DoesNotThrow_WhenTokenAlreadyRevoked()
    {
        // Arrange
        var user = SeedUser();
        var refreshToken = new RefreshToken
        {
            Token = "revoked-token",
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = true,
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(refreshToken);
        _context.SaveChanges();

        var request = new LogoutRequest { RefreshToken = "revoked-token" };

        // Act - should not throw
        await _service.LogoutAsync(request);
        Assert.True(true);
    }

    [Fact]
    public async Task RefreshAsync_ReturnsNewTokens_WhenValid()
    {
        // Arrange
        var user = SeedUser();
        var oldRefreshToken = new RefreshToken
        {
            Token = "old-refresh-token",
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(oldRefreshToken);
        _context.SaveChanges();

        _tokenServiceMock.Setup(t => t.GenerateToken(user.Id, user.Role))
            .ReturnsAsync(("new-access-token", "new-refresh-token"));

        var request = new RefreshRequest { RefreshToken = "old-refresh-token" };

        // Act
        var result = await _service.RefreshAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-refresh-token", result.RefreshToken);
        Assert.True(oldRefreshToken.IsRevoked);
    }

    [Fact]
    public async Task RefreshAsync_Throws_WhenTokenEmpty()
    {
        // Arrange
        var request = new RefreshRequest { RefreshToken = "" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.RefreshAsync(request));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("Токен не был передан", ex.Message);
    }

    [Fact]
    public async Task RefreshAsync_Throws_WhenTokenNotFound()
    {
        // Arrange
        var request = new RefreshRequest { RefreshToken = "nonexistent" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.RefreshAsync(request));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task RefreshAsync_Throws_WhenTokenExpired()
    {
        // Arrange
        var user = SeedUser();
        var expiredToken = new RefreshToken
        {
            Token = "expired-token",
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(-1),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow.AddDays(-8)
        };
        _context.RefreshTokens.Add(expiredToken);
        _context.SaveChanges();

        var request = new RefreshRequest { RefreshToken = "expired-token" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.RefreshAsync(request));
        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("истек", ex.Message);
    }

    [Fact]
    public async Task RefreshAsync_Throws_WhenTokenRevoked()
    {
        // Arrange
        var user = SeedUser();
        var revokedToken = new RefreshToken
        {
            Token = "revoked-token",
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = true,
            CreatedAt = DateTime.UtcNow
        };
        _context.RefreshTokens.Add(revokedToken);
        _context.SaveChanges();

        var request = new RefreshRequest { RefreshToken = "revoked-token" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.RefreshAsync(request));
        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("отозван", ex.Message);
    }
}
