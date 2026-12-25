using AvikLibrary.Api.v1.dto.Loan;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AvikLibrary.Tests;

public class LoanServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly LoanService _service;

    public LoanServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _config = TestDbContextHelper.CreateTestConfiguration();
        _service = new LoanService(_context, _config);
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

    private BookCopy SeedCopy(Book book, BookCopyStatus status = BookCopyStatus.Available, int inventoryNumber = 1)
    {
        var copy = new BookCopy
        {
            BookId = book.Id,
            InventoryNumber = inventoryNumber,
            Status = status,
            CreatedAt = DateTime.UtcNow
        };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();
        return copy;
    }

    private Reader SeedReader(string ticketNumber = "READER-001", bool isActive = true)
    {
        var reader = new Reader
        {
            TicketNumber = ticketNumber,
            FullName = "Тестовый Читатель",
            Category = "student",
            GroupId = 1,
            IsActive = isActive,
            ReservationCount = 0,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Readers.Add(reader);
        _context.SaveChanges();
        return reader;
    }

    #endregion

    [Fact]
    public async Task CreateLoan_CreatesLoanAndUpdatesCopyStatus()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 1);
        var reader = SeedReader();

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act
        await _service.CreateLoan(dto);

        // Assert
        var loan = await _context.Loans.FirstOrDefaultAsync(l => l.CopyId == copy.Id);
        Assert.NotNull(loan);
        Assert.Equal(reader.Id, loan.ReaderId);
        Assert.Null(loan.ReturnDate);

        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Loaned, updatedCopy.Status);
    }

    [Fact]
    public async Task CreateLoan_Throws_WhenCopyNotFound()
    {
        // Arrange
        var reader = SeedReader();
        var dto = new CreateLoan
        {
            CopyId = 999,
            ReaderId = reader.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateLoan(dto));
        Assert.Equal(404, ex.StatusCode);
        Assert.Contains("не найден", ex.Message);
    }

    [Fact]
    public async Task CreateLoan_Throws_WhenCopyNotAvailable()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Loaned, 2);
        var reader = SeedReader();

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateLoan(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("недоступен", ex.Message);
    }

    [Fact]
    public async Task CreateLoan_AcceptsReservedCopy()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Reserved, 3);
        var reader = SeedReader();

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act
        await _service.CreateLoan(dto);

        // Assert
        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Loaned, updatedCopy.Status);
    }

    [Fact]
    public async Task CreateLoan_Throws_WhenReaderNotFound()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 4);

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = 999,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateLoan(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task CreateLoan_Throws_WhenReaderInactive()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 5);
        var reader = SeedReader("READER-INACTIVE", isActive: false);

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateLoan(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("неактивен", ex.Message);
    }

    [Fact]
    public async Task CreateLoan_Throws_WhenCopyAlreadyHasActiveLoan()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 6);
        var reader1 = SeedReader("READER-001");
        var reader2 = SeedReader("READER-002");

        // First loan
        var loan1 = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader1.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = null,
            LibrarianId = null
        };
        _context.Loans.Add(loan1);
        _context.SaveChanges();

        var dto = new CreateLoan
        {
            CopyId = copy.Id,
            ReaderId = reader2.Id,
            DueDate = DateTime.UtcNow.Date.AddDays(14)
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateLoan(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("уже выдан", ex.Message);
    }

    [Fact]
    public async Task ReturnLoan_ReturnsBookAndUpdatesCopyStatus()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Loaned, 7);
        var reader = SeedReader();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = null,
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        var dto = new ReturnLoan { LoanId = loan.Id };

        // Act
        await _service.ReturnLoan(dto);

        // Assert
        var updatedLoan = await _context.Loans.FindAsync(loan.Id);
        Assert.NotNull(updatedLoan.ReturnDate);

        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Available, updatedCopy.Status);
    }

    [Fact]
    public async Task ReturnLoan_Throws_WhenLoanNotFound()
    {
        // Arrange
        var dto = new ReturnLoan { LoanId = 999 };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.ReturnLoan(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task ReturnLoan_Throws_WhenAlreadyReturned()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 8);
        var reader = SeedReader();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = DateTime.UtcNow.Date,
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        var dto = new ReturnLoan { LoanId = loan.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.ReturnLoan(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("уже возвращена", ex.Message);
    }

    [Fact]
    public async Task CalculateFine_ReturnsZero_WhenReturnedOnTime()
    {
        // Arrange - we test via GetAllLoans which includes FineAmount
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 9);
        var reader = SeedReader();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = DateTime.UtcNow.Date.AddDays(5), // returned before due date
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        // Act
        var loans = await _service.GetAllLoans(1, 10, null, null);

        // Assert
        var loanDto = loans.FirstOrDefault(l => l.Id == loan.Id);
        Assert.NotNull(loanDto);
        Assert.Equal(0, loanDto.FineAmount);
    }

    [Fact]
    public async Task CalculateFine_ReturnsPositive_WhenOverdue()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 10);
        var reader = SeedReader();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date.AddDays(-20),
            DueDate = DateTime.UtcNow.Date.AddDays(-10), // due 10 days ago
            ReturnDate = DateTime.UtcNow.Date, // returned today (10 days overdue)
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        // Act
        var loans = await _service.GetAllLoans(1, 10, null, null);

        // Assert
        var loanDto = loans.FirstOrDefault(l => l.Id == loan.Id);
        Assert.NotNull(loanDto);
        Assert.Equal(100.00m, loanDto.FineAmount); // 10 days * 10 per day
    }

    [Fact]
    public async Task GetAllLoans_FiltersByReaderId()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 11);
        var reader1 = SeedReader("READER-001");
        var reader2 = SeedReader("READER-002");

        var loan1 = new Loan { CopyId = copy.Id, ReaderId = reader1.Id, LoanDate = DateTime.UtcNow.Date, DueDate = DateTime.UtcNow.Date.AddDays(14), ReturnDate = null, LibrarianId = null };
        var loan2 = new Loan { CopyId = copy.Id, ReaderId = reader2.Id, LoanDate = DateTime.UtcNow.Date, DueDate = DateTime.UtcNow.Date.AddDays(14), ReturnDate = null, LibrarianId = null };
        _context.Loans.AddRange(loan1, loan2);
        _context.SaveChanges();

        // Act
        var loans = await _service.GetAllLoans(1, 10, reader1.Id, null);

        // Assert
        Assert.All(loans, l => Assert.Equal(reader1.Id, l.ReaderId));
    }

    [Fact]
    public async Task GetAllLoans_FiltersOverdueOnly()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 12);
        var reader = SeedReader();

        var overdueLoan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date.AddDays(-20),
            DueDate = DateTime.UtcNow.Date.AddDays(-10),
            ReturnDate = null,
            LibrarianId = null
        };
        var currentLoan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = null,
            LibrarianId = null
        };
        _context.Loans.AddRange(overdueLoan, currentLoan);
        _context.SaveChanges();

        // Act
        var loans = await _service.GetAllLoans(1, 10, null, true);

        // Assert
        Assert.All(loans, l => Assert.Null(l.ReturnDate));
        Assert.True(loans.All(l => l.DueDate < DateTime.UtcNow.Date));
    }

    [Fact]
    public async Task DeleteLoan_ReleasesCopy_WhenActive()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Loaned, 13);
        var reader = SeedReader();

        var loan = new Loan
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            LoanDate = DateTime.UtcNow.Date,
            DueDate = DateTime.UtcNow.Date.AddDays(14),
            ReturnDate = null,
            LibrarianId = null
        };
        _context.Loans.Add(loan);
        _context.SaveChanges();

        // Act
        await _service.DeleteLoan(loan.Id);

        // Assert
        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Available, updatedCopy.Status);
        var deletedLoan = await _context.Loans.FindAsync(loan.Id);
        Assert.Null(deletedLoan);
    }
}
