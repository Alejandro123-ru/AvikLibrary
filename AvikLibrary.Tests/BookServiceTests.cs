using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AvikLibrary.Tests;

public class BookServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly BookService _service;

    public BookServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _service = new BookService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private Author SeedAuthor(string fullName = "Тестовый Автор")
    {
        var author = new Author { FullName = fullName };
        _context.Authors.Add(author);
        _context.SaveChanges();
        return author;
    }

    private Book SeedBook(Author author, string isbn = "978-5-17-118123-4", string title = "Тестовая книга")
    {
        var book = new Book
        {
            Isbn = isbn,
            Title = title,
            Description = "Описание",
            AuthorId = author.Id,
            Publisher = "Тестовое издательство",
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
    public async Task GetAllBooks_ReturnsAllBooks_WhenNoSearchTerm()
    {
        // Arrange
        var author = SeedAuthor();
        SeedBook(author, "978-5-17-000001-1", "Книга 1");
        SeedBook(author, "978-5-17-000002-2", "Книга 2");

        // Act
        var result = await _service.GetAllBooks(1, 10, null);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
    }

    [Fact]
    public async Task GetAllBooks_FiltersBySearchTerm()
    {
        // Arrange
        var author = SeedAuthor("Иван Иванов");
        SeedBook(author, "978-5-17-000001-1", "Мастер и Маргарита");
        SeedBook(author, "978-5-17-000002-2", "Белая гвардия");

        // Act
        var result = await _service.GetAllBooks(1, 10, "мастер");

        // Assert
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("Мастер и Маргарита", result.Items[0].Title);
    }

    [Fact]
    public async Task GetBookById_ReturnsBook_WhenExists()
    {
        // Arrange
        var author = SeedAuthor();
        var book = SeedBook(author);

        // Act
        var result = await _service.GetBookById(book.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(book.Id, result.Id);
        Assert.Equal(book.Title, result.Title);
        Assert.Equal(book.Isbn, result.Isbn);
    }

    [Fact]
    public async Task GetBookById_ThrowsApiException_WhenNotFound()
    {
        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.GetBookById(999));
        Assert.Equal(404, ex.StatusCode);
        Assert.Contains("не найдена", ex.Message);
    }

    [Fact]
    public async Task CreateBook_CreatesBookAndCopies()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new CreateBook
        {
            Isbn = "978-5-17-999999-9",
            Title = "Новая книга",
            Description = "Описание новой книги",
            AuthorId = author.Id,
            Publisher = "Новое изд-во",
            PublishYear = 2024,
            UbcBkb = "УДК 999",
            Quantity = 3,
            PhysicalCondition = "Good"
        };

        // Act
        var result = await _service.CreateBook(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Isbn, result.Isbn);

        // Verify copies were created
        var copies = _context.BookCopies.Where(c => c.BookId == result.Id).ToList();
        Assert.Equal(3, copies.Count);
        Assert.All(copies, c => Assert.Equal(BookCopyStatus.Available, c.Status));
        Assert.All(copies, c => Assert.Equal(BookCopyCondition.Good, c.PhysicalCondition));
    }

    [Fact]
    public async Task CreateBook_CreatesCopiesWithNewCondition()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new CreateBook
        {
            Isbn = "978-5-17-000000-1",
            Title = "Новая книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 2,
            PhysicalCondition = "Новая"
        };

        // Act
        var result = await _service.CreateBook(dto);

        // Assert
        var copies = _context.BookCopies.Where(c => c.BookId == result.Id).ToList();
        Assert.Equal(2, copies.Count);
        Assert.All(copies, c => Assert.Equal(BookCopyCondition.New, c.PhysicalCondition));
    }

    [Fact]
    public async Task CreateBook_CreatesCopiesWithPoorCondition()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new CreateBook
        {
            Isbn = "978-5-17-000000-2",
            Title = "Книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 1,
            PhysicalCondition = "Плохое"
        };

        // Act
        var result = await _service.CreateBook(dto);

        // Assert
        var copies = _context.BookCopies.Where(c => c.BookId == result.Id).ToList();
        Assert.Single(copies);
        Assert.Equal(BookCopyCondition.Poor, copies[0].PhysicalCondition);
    }

    [Fact]
    public async Task CreateBook_Throws_WhenIsbnAlreadyExists()
    {
        // Arrange
        var author = SeedAuthor();
        SeedBook(author, "978-5-17-111111-1", "Существующая книга");

        var dto = new CreateBook
        {
            Isbn = "978-5-17-111111-1",
            Title = "Другая книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 1,
            PhysicalCondition = "Good"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateBook(dto));
        Assert.Equal(409, ex.StatusCode);
        Assert.Contains("уже существует", ex.Message);
    }

    [Fact]
    public async Task CreateBook_Throws_WhenQuantityIsZero()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new CreateBook
        {
            Isbn = "978-5-17-000000-0",
            Title = "Книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 0,
            PhysicalCondition = "Good"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateBook(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task CreateBook_Throws_WhenInvalidPhysicalCondition()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new CreateBook
        {
            Isbn = "978-5-17-000000-0",
            Title = "Книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 1,
            PhysicalCondition = "InvalidCondition"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateBook(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task UpdateBook_UpdatesBookFields()
    {
        // Arrange
        var author = SeedAuthor();
        var book = SeedBook(author, "978-5-17-000001-1", "Старое название");

        var dto = new UpdateBook
        {
            Isbn = "978-5-17-000001-1",
            Title = "Новое название",
            Description = "Новое описание",
            AuthorId = author.Id,
            Publisher = "Новое изд-во",
            PublishYear = 2025,
            UbcBkb = "Новый УДК"
        };

        // Act
        var result = await _service.UpdateBook(book.Id, dto);

        // Assert
        Assert.Equal("Новое название", result.Title);
        Assert.Equal("Новое описание", result.Description);
        Assert.Equal(2025, result.PublishYear);
        Assert.Equal("Новый УДК", result.Ubc);
    }

    [Fact]
    public async Task UpdateBook_Throws_WhenBookNotFound()
    {
        // Arrange
        var author = SeedAuthor();
        var dto = new UpdateBook
        {
            Isbn = "978-5-17-000001-1",
            Title = "Книга",
            AuthorId = author.Id,
            Publisher = "Изд-во",
            PublishYear = 2024
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.UpdateBook(999, dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_DeletesBook_WhenNoActiveLoans()
    {
        // Arrange
        var author = SeedAuthor();
        var book = SeedBook(author);

        // Act
        await _service.DeleteBook(book.Id);

        // Assert
        var deletedBook = await _context.Books.FindAsync(book.Id);
        Assert.Null(deletedBook);
    }

    [Fact]
    public async Task DeleteBook_Throws_WhenActiveLoansExist()
    {
        // Arrange
        var author = SeedAuthor();
        var book = SeedBook(author);
        var copy = new BookCopy
        {
            BookId = book.Id,
            InventoryNumber = 1,
            Status = BookCopyStatus.Loaned,
            CreatedAt = DateTime.UtcNow
        };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = 1,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = null,
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.DeleteBook(book.Id));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("активные выдачи", ex.Message);
    }
}
