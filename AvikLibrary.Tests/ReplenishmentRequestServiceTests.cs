using AvikLibrary.Api.v1.dto.Replenishment;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AvikLibrary.Tests;

public class ReplenishmentRequestServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ReplenishmentRequestService _service;

    public ReplenishmentRequestServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _service = new ReplenishmentRequestService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private User SeedUser(int id, string login, UserRole role)
    {
        var user = new User
        {
            Id = id,
            Login = login,
            PasswordHash = "password",
            FirstName = "Имя",
            LastName = "Фамилия",
            Role = role
        };
        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    #endregion

    [Fact]
    public async Task GetAllRequests_ReturnsAllRequests_ForLibrarian()
    {
        // Arrange
        var teacher = SeedUser(1, "teacher@test.ru", UserRole.Teacher);
        _context.BookReplenishmentRequests.Add(new BookReplenishmentRequest
        {
            TeacherId = teacher.Id,
            Title = "Заявка 1",
            Message = "Сообщение 1",
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            IsReviewed = true
        });
        _context.BookReplenishmentRequests.Add(new BookReplenishmentRequest
        {
            TeacherId = teacher.Id,
            Title = "Заявка 2",
            Message = null,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            IsReviewed = false
        });
        _context.SaveChanges();

        // Act
        var result = await _service.GetAllRequests(null, librarian: true);

        // Assert
        Assert.Equal(2, result.Count);
        // Unreviewed first
        Assert.False(result[0].IsReviewed);
        Assert.True(result[1].IsReviewed);
    }

    [Fact]
    public async Task GetAllRequests_ReturnsOnlyTeacherRequests_ForNonLibrarian()
    {
        // Arrange
        var teacher1 = SeedUser(1, "teacher1@test.ru", UserRole.Teacher);
        var teacher2 = SeedUser(2, "teacher2@test.ru", UserRole.Teacher);

        _context.BookReplenishmentRequests.Add(new BookReplenishmentRequest
        {
            TeacherId = teacher1.Id,
            Title = "Заявка учителя 1",
            CreatedAt = DateTime.UtcNow,
            IsReviewed = false
        });
        _context.BookReplenishmentRequests.Add(new BookReplenishmentRequest
        {
            TeacherId = teacher2.Id,
            Title = "Заявка учителя 2",
            CreatedAt = DateTime.UtcNow,
            IsReviewed = false
        });
        _context.SaveChanges();

        // Act
        var result = await _service.GetAllRequests(teacher1.Id, librarian: false);

        // Assert
        Assert.Single(result);
        Assert.Equal(teacher1.Id, result[0].TeacherId);
        Assert.Equal("Заявка учителя 1", result[0].Title);
    }

    [Fact]
    public async Task CreateRequest_CreatesRequest()
    {
        // Arrange
        var teacher = SeedUser(1, "teacher@test.ru", UserRole.Teacher);
        var dto = new CreateReplenishmentRequest
        {
            Title = "Новая заявка",
            Message = "Пожалуйста, закупите книгу"
        };

        // Act
        var result = await _service.CreateRequest(teacher.Id, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(teacher.Id, result.TeacherId);
        Assert.Equal("Новая заявка", result.Title);
        Assert.Equal("Пожалуйста, закупите книгу", result.Message);
        Assert.False(result.IsReviewed);

        var saved = await _context.BookReplenishmentRequests.FindAsync(result.Id);
        Assert.NotNull(saved);
    }

    [Fact]
    public async Task CreateRequest_Throws_WhenTitleEmpty()
    {
        // Arrange
        var teacher = SeedUser(1, "teacher@test.ru", UserRole.Teacher);
        var dto = new CreateReplenishmentRequest { Title = "", Message = "Сообщение" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateRequest(teacher.Id, dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("обязателен", ex.Message);
    }

    [Fact]
    public async Task CreateRequest_Throws_WhenTitleWhitespace()
    {
        // Arrange
        var teacher = SeedUser(1, "teacher@test.ru", UserRole.Teacher);
        var dto = new CreateReplenishmentRequest { Title = "   ", Message = "Сообщение" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateRequest(teacher.Id, dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task ReviewRequest_MarksAsReviewed()
    {
        // Arrange
        var teacher = SeedUser(1, "teacher@test.ru", UserRole.Teacher);
        var request = new BookReplenishmentRequest
        {
            TeacherId = teacher.Id,
            Title = "Заявка",
            CreatedAt = DateTime.UtcNow,
            IsReviewed = false
        };
        _context.BookReplenishmentRequests.Add(request);
        _context.SaveChanges();

        // Act
        await _service.ReviewRequest(request.Id);

        // Assert
        var updated = await _context.BookReplenishmentRequests.FindAsync(request.Id);
        Assert.True(updated.IsReviewed);
    }

    [Fact]
    public async Task ReviewRequest_Throws_WhenNotFound()
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.ReviewRequest(999));
        Assert.Equal(404, ex.StatusCode);
        Assert.Contains("не найдена", ex.Message);
    }
}
