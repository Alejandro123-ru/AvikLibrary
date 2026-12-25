using AvikLibrary.Api.v1.dto.Reservation;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AvikLibrary.Tests;

public class ReservationServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ReservationService _service;

    public ReservationServiceTests()
    {
        _context = TestDbContextHelper.CreateInMemoryContext(Guid.NewGuid().ToString());
        _service = new ReservationService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region Seed Data

    private Book SeedBook(string isbn = "9785171181234")
    {
        var author = new Author { FullName = "Автор" };
        _context.Authors.Add(author);
        _context.SaveChanges();

        var book = new Book { Isbn = isbn, Title = "Книга", Description = "Описание", AuthorId = author.Id, Publisher = "Изд-во", PublishYear = 2023, UbcBkb = "УДК 123", CreatedAt = DateTime.UtcNow };
        _context.Books.Add(book);
        _context.SaveChanges();
        return book;
    }

    private BookCopy SeedCopy(Book book, BookCopyStatus status = BookCopyStatus.Available, int inventoryNumber = 1)
    {
        var copy = new BookCopy { BookId = book.Id, InventoryNumber = inventoryNumber, Status = status, CreatedAt = DateTime.UtcNow };
        _context.BookCopies.Add(copy);
        _context.SaveChanges();
        return copy;
    }

    private Reader SeedReader(string ticketNumber = "READER-001", bool isActive = true, int reservationCount = 0)
    {
        var reader = new Reader
        {
            TicketNumber = ticketNumber,
            FullName = "Читатель",
            Category = "student",
            GroupId = 1,
            IsActive = isActive,
            ReservationCount = reservationCount,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Readers.Add(reader);
        _context.SaveChanges();
        return reader;
    }

    #endregion

    [Fact]
    public async Task CreateReservation_CreatesReservationAndUpdatesCopy()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 1);
        var reader = SeedReader();

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = reader.Id };

        // Act
        var result = await _service.CreateReservation(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(copy.Id, result.CopyId);
        Assert.Equal(reader.Id, result.ReaderId);
        Assert.False(result.IsPickedUp);
        Assert.False(result.IsCancelled);

        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Reserved, updatedCopy.Status);

        var updatedReader = await _context.Readers.FindAsync(reader.Id);
        Assert.Equal(1, updatedReader.ReservationCount);

        var reservation = await _context.BookReservations.FindAsync(result.Id);
        Assert.NotNull(reservation);
        Assert.Equal(DateTime.UtcNow.AddDays(3).Date, reservation.ExpiresAt.Date);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenCopyNotFound()
    {
        // Arrange
        var reader = SeedReader();
        var dto = new CreateReservation { CopyId = 999, ReaderId = reader.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenCopyNotAvailable()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Loaned, 2);
        var reader = SeedReader();

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = reader.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("недоступен", ex.Message);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenReaderNotFound()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 3);

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = 999 };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenReaderInactive()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 4);
        var reader = SeedReader("READER-INACTIVE", isActive: false);

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = reader.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("неактивен", ex.Message);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenReservationLimitExceeded()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 5);
        var reader = SeedReader("READER-LIMIT", isActive: true, reservationCount: 4);

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = reader.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("максимальное количество", ex.Message);
    }

    [Fact]
    public async Task CreateReservation_Throws_WhenCopyAlreadyReserved()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Available, 6);
        var reader1 = SeedReader("READER-001");
        var reader2 = SeedReader("READER-002");

        // Existing reservation on an Available copy (simulating reserved state via reservation record)
        var existing = new BookReservation
        {
            CopyId = copy.Id,
            ReaderId = reader1.Id,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(3),
            IsPickedUp = false,
            IsCancelled = false
        };
        _context.BookReservations.Add(existing);
        reader1.ReservationCount = 1;
        _context.SaveChanges();

        var dto = new CreateReservation { CopyId = copy.Id, ReaderId = reader2.Id };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ApiException>(() => _service.CreateReservation(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("уже есть активное бронирование", ex.Message);
    }

    [Fact]
    public async Task GetActiveReservationsByReader_ReturnsActiveReservations()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Reserved, 7);
        var reader = SeedReader();

        var reservation = new BookReservation
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(3),
            IsPickedUp = false,
            IsCancelled = false
        };
        _context.BookReservations.Add(reservation);
        _context.SaveChanges();

        // Act
        var result = await _service.GetActiveReservationsByReader(reader.Id);

        // Assert
        Assert.Single(result);
        Assert.Equal(reservation.Id, result[0].Id);
    }

    [Fact]
    public async Task CancelExpiredReservations_CancelsExpiredAndRestoresCopy()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Reserved, 8);
        var reader = SeedReader("READER-EXPIRED", reservationCount: 1);

        var expired = new BookReservation
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            ReservedAt = DateTime.UtcNow.AddDays(-5),
            ExpiresAt = DateTime.UtcNow.AddDays(-2), // expired
            IsPickedUp = false,
            IsCancelled = false
        };
        _context.BookReservations.Add(expired);
        _context.SaveChanges();

        // Act
        await _service.CancelExpiredReservations();

        // Assert
        var updatedReservation = await _context.BookReservations.FindAsync(expired.Id);
        Assert.True(updatedReservation.IsCancelled);

        var updatedCopy = await _context.BookCopies.FindAsync(copy.Id);
        Assert.Equal(BookCopyStatus.Available, updatedCopy.Status);

        var updatedReader = await _context.Readers.FindAsync(reader.Id);
        Assert.Equal(0, updatedReader.ReservationCount);
    }

    [Fact]
    public async Task CancelExpiredReservations_DoesNotCancelActiveReservations()
    {
        // Arrange
        var book = SeedBook();
        var copy = SeedCopy(book, BookCopyStatus.Reserved, 9);
        var reader = SeedReader();

        var active = new BookReservation
        {
            CopyId = copy.Id,
            ReaderId = reader.Id,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(5), // not expired
            IsPickedUp = false,
            IsCancelled = false
        };
        _context.BookReservations.Add(active);
        _context.SaveChanges();

        // Act
        await _service.CancelExpiredReservations();

        // Assert
        var updatedReservation = await _context.BookReservations.FindAsync(active.Id);
        Assert.False(updatedReservation.IsCancelled);
    }
}
