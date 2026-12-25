using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AvikLibrary.Tests;

public class BookCopyServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly BookCopyService _service;

    public BookCopyServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _service = new BookCopyService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private Book SeedBook(string isbn = "9785171181234", string title = "Тестовая книга")
    {
        var author = new Author { FullName = "Автор" };
        _context.Authors.Add(author);
        _context.SaveChanges();

        var book = new Book
        {
            Isbn = isbn,
            Title = title,
            Description = "Описание",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2023,
            UbcBkb = "УДК 123",
            CreatedAt = DateTime.UtcNow
        };
        _context.Books.Add(book);
        _context.SaveChanges();
        return book;
    }

    #endregion

    [Fact]
    public async Task GetAllCopies_ReturnsAllCopies()
    {
        // Arrange
        var book = SeedBook();
        _context.BookCopies.Add(new BookCopy { BookId = book.Id, InventoryNumber = 1, Status = BookCopyStatus.Available, CreatedAt = DateTime.UtcNow });
        _context.BookCopies.Add(new BookCopy { BookId = book.Id, InventoryNumber = 2, Status = BookCopyStatus.Loaned, CreatedAt = DateTime.UtcNow });
        _context.SaveChanges();

        // Act
        var result = await _service.GetAllCopies();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetCopyById_ReturnsCopy_WhenExists()
    {
        // Arrange
        var book = SeedBook();
        var copy = new BookCopy { BookId = book.Id, InventoryNumber = 1, Status = BookCopyStatus.Available, CreatedAt = DateTime.UtcNow };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();

        // Act
        var result = await _service.GetCopyById(copy.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(copy.Id, result.Id);
        Assert.Equal(1, result.InventoryNumber);
    }

    [Fact]
    public async Task GetCopyById_ReturnsNull_WhenNotExists()
    {
        // Act
        var result = await _service.GetCopyById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCopy_CreatesCopy()
    {
        // Arrange
        var book = SeedBook();
        var dto = new CreateBookCopy
        {
            BookId = book.Id,
            InventoryNumber = 42,
            Status = BookCopyStatus.Available
        };

        // Act
        await _service.CreateCopy(dto);

        // Assert
        var copy = await _context.BookCopies.FirstOrDefaultAsync(c => c.InventoryNumber == 42);
        Assert.NotNull(copy);
        Assert.Equal(book.Id, copy.BookId);
        Assert.Equal(BookCopyStatus.Available, copy.Status);
    }

    [Fact]
    public async Task CreateCopy_Throws_WhenBookNotFound()
    {
        // Arrange
        var dto = new CreateBookCopy
        {
            BookId = 999,
            InventoryNumber = 1,
            Status = BookCopyStatus.Available
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateCopy(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task CreateCopiesBatch_CreatesMultipleCopies()
    {
        // Arrange
        var book = SeedBook();
        var dto = new CreateBookCopiesBatch
        {
            BookId = book.Id,
            Quantity = 5,
            PhysicalCondition = "Good"
        };

        // Act
        await _service.CreateCopiesBatch(dto);

        // Assert
        var copies = _context.BookCopies.Where(c => c.BookId == book.Id).ToList();
        Assert.Equal(5, copies.Count);
        Assert.All(copies, c => Assert.Equal(BookCopyStatus.Available, c.Status));
        Assert.All(copies, c => Assert.Equal(BookCopyCondition.Good, c.PhysicalCondition));

        // Verify inventory numbers are sequential starting from 1
        var inventoryNumbers = copies.Select(c => c.InventoryNumber).OrderBy(n => n).ToList();
        Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, inventoryNumbers);
    }

    [Fact]
    public async Task CreateCopiesBatch_ContinuesInventoryNumberSequence()
    {
        // Arrange
        var book = SeedBook();
        _context.BookCopies.Add(new BookCopy { BookId = book.Id, InventoryNumber = 10, Status = BookCopyStatus.Available, CreatedAt = DateTime.UtcNow });
        _context.SaveChanges();

        var dto = new CreateBookCopiesBatch
        {
            BookId = book.Id,
            Quantity = 3,
            PhysicalCondition = "New"
        };

        // Act
        await _service.CreateCopiesBatch(dto);

        // Assert
        var copies = _context.BookCopies.Where(c => c.BookId == book.Id && c.InventoryNumber > 10).ToList();
        Assert.Equal(3, copies.Count);
        Assert.All(copies, c => Assert.Equal(BookCopyCondition.New, c.PhysicalCondition));
    }

    [Fact]
    public async Task CreateCopiesBatch_Throws_WhenBookNotFound()
    {
        // Arrange
        var dto = new CreateBookCopiesBatch
        {
            BookId = 999,
            Quantity = 1,
            PhysicalCondition = "Good"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateCopiesBatch(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task CreateCopiesBatch_Throws_WhenQuantityZero()
    {
        // Arrange
        var book = SeedBook();
        var dto = new CreateBookCopiesBatch
        {
            BookId = book.Id,
            Quantity = 0,
            PhysicalCondition = "Good"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateCopiesBatch(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task UpdateCopyStatus_UpdatesStatus()
    {
        // Arrange
        var book = SeedBook();
        var copy = new BookCopy { BookId = book.Id, InventoryNumber = 1, Status = BookCopyStatus.Available, CreatedAt = DateTime.UtcNow };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();

        var dto = new UpdateBookCopyStatus { Status = BookCopyStatus.Loaned };

        // Act
        await _service.UpdateCopyStatus(copy.Id, dto);

        // Assert
        var updated = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Loaned, updated.Status);
    }

    [Fact]
    public async Task UpdateCopyStatus_Throws_WhenCopyNotFound()
    {
        // Arrange
        var dto = new UpdateBookCopyStatus { Status = BookCopyStatus.Loaned };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.UpdateCopyStatus(999, dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task DeleteCopy_RemovesCopy()
    {
        // Arrange
        var book = SeedBook();
        var copy = new BookCopy { BookId = book.Id, InventoryNumber = 1, Status = BookCopyStatus.Available, CreatedAt = DateTime.UtcNow };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();

        // Act
        await _service.DeleteCopy(copy.Id);

        // Assert
        var deleted = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteCopy_Throws_WhenCopyNotFound()
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.DeleteCopy(999));
        Assert.Equal(404, ex.StatusCode);
    }
}
