using AvikLibrary.Api.v1.dto.Reader;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AvikLibrary.Tests;

public class ReaderServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ReaderService _service;

    public ReaderServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _service = new ReaderService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private Group SeedGroup(string name = "Группа 1")
    {
        var group = new Group { Name = name, Speciality = "Специальность" };
        _context.Groups.Add(group);
        _context.SaveChanges();
        return group;
    }

    #endregion

    [Fact]
    public async Task GetAllReaders_ReturnsAllReaders()
    {
        // Arrange
        var group = SeedGroup();
        _context.Readers.Add(new Reader
        {
            TicketNumber = "R-001",
            FullName = "Читатель 1",
            Category = "student",
            GroupId = group.Id,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        });
        _context.Readers.Add(new Reader
        {
            TicketNumber = "R-002",
            FullName = "Читатель 2",
            Category = "student",
            GroupId = group.Id,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        });
        _context.SaveChanges();

        // Act
        var result = await _service.GetAllReaders();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetReaderById_ReturnsReader_WhenExists()
    {
        // Arrange
        var group = SeedGroup();
        var reader = new Reader
        {
            TicketNumber = "R-001",
            FullName = "Читатель 1",
            Category = "student",
            GroupId = group.Id,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Readers.Add(reader);
        _context.SaveChanges();

        // Act
        var result = await _service.GetReaderById(reader.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(reader.Id, result.Id);
        Assert.Equal("R-001", result.TicketNumber);
    }

    [Fact]
    public async Task GetReaderById_ReturnsNull_WhenNotExists()
    {
        // Act
        var result = await _service.GetReaderById(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateReader_CreatesReader()
    {
        // Arrange
        var dto = new CreateReader
        {
            TicketNumber = "R-NEW",
            FullName = "Новый Читатель",
            Category = "student",
            GroupId = 1,
            Phone = "+79001234567",
            Email = "reader@test.ru"
        };

        // Act
        await _service.CreateReader(dto);

        // Assert
        var reader = await _context.Readers.FirstOrDefaultAsync(r => r.TicketNumber == "R-NEW");
        Assert.NotNull(reader);
        Assert.Equal("Новый Читатель", reader.FullName);
        Assert.True(reader.IsActive);
    }

    [Fact]
    public async Task CreateReader_Throws_WhenTicketNumberExists()
    {
        // Arrange
        _context.Readers.Add(new Reader
        {
            TicketNumber = "R-EXIST",
            FullName = "Существующий",
            Category = "student",
            GroupId = 1,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        });
        _context.SaveChanges();

        var dto = new CreateReader
        {
            TicketNumber = "R-EXIST",
            FullName = "Другой",
            Category = "student"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReader(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("уже существует", ex.Message);
    }

    [Fact]
    public async Task UpdateReader_UpdatesReaderFields()
    {
        // Arrange
        var reader = new Reader
        {
            TicketNumber = "R-UPDATE",
            FullName = "Старое имя",
            Category = "student",
            GroupId = 1,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Readers.Add(reader);
        _context.SaveChanges();

        var dto = new UpdateReader
        {
            FullName = "Новое имя",
            Category = "teacher",
            GroupId = 2,
            Phone = "+79009999999",
            Email = "new@test.ru",
            IsActive = true
        };

        // Act
        await _service.UpdateReader(reader.Id, dto);

        // Assert
        var updated = await _context.Readers.FindAsync(reader.Id);
        Assert.Equal("Новое имя", updated.FullName);
        Assert.Equal("teacher", updated.Category);
        Assert.Equal("+79009999999", updated.Phone);
    }

    [Fact]
    public async Task UpdateReader_Throws_WhenNotFound()
    {
        // Arrange
        var dto = new UpdateReader
        {
            FullName = "Имя",
            Category = "student"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.UpdateReader(999, dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task DeleteReader_RemovesReader()
    {
        // Arrange
        var reader = new Reader
        {
            TicketNumber = "R-DELETE",
            FullName = "Читатель",
            Category = "student",
            GroupId = 1,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Readers.Add(reader);
        _context.SaveChanges();

        // Act
        await _service.DeleteReader(reader.Id);

        // Assert
        var deleted = await _context.Readers.FindAsync(reader.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteReader_Throws_WhenNotFound()
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.DeleteReader(999));
        Assert.Equal(404, ex.StatusCode);
    }
}

// Need UpdateReader DTO - check if it exists, if not we'll use the one from the project
// The project has UpdateReader in Api/v1/dto/Reader/UpdateReader.cs
