using AvikLibrary.Api.v1.dto.Reservation;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class ReservationService : IReservationService
    {
        private readonly AppDbContext _db;

        public ReservationService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<GetReservationResponse> CreateReservation(CreateReservation dto)
        {
            await CancelExpiredReservations();

            var copy = await _db.BookCopies.FindAsync(dto.CopyId);
            if (copy == null)
                throw new ApiException("Экземпляр книги не найден", 404);
            if (copy.Status != BookCopyStatus.Available)
                throw new ApiException("Экземпляр книги недоступен для бронирования", 400);

            // dto.ReaderId приходит с фронтенда как Users.Id (из claim nameid JWT-токена),
            // а не как Id из таблицы Readers. Эти таблицы имеют разные первичные ключи,
            // поэтому прямой поиск Readers.FindAsync(dto.ReaderId) не находит запись и
            // бронирование падал с 404 "Читатель не найден".
            //
            // Исправление: ищем пользователя по Users.Id, а затем берём связанного читателя
            // через навигационное свойство User.Reader.
            var user = await _db.Users
                .Include(u => u.Reader)
                .FirstOrDefaultAsync(u => u.Id == dto.ReaderId)
                ?? throw new ApiException("Читатель не найден", 404);
            Reader reader = user.Reader
                ?? throw new ApiException("Читатель не найден", 404);
            if (!reader.IsActive)
                throw new ApiException("Читатель неактивен", 400);

            // Лимит активных броней: не более 4
            if (reader.ReservationCount >= 4)
                throw new ApiException("Читатель уже имеет максимальное количество активных броней (4)", 400);

            // Проверяем, что нет активной брони на этот экземпляр
            var existingReservation = await _db.BookReservations
                .AnyAsync(r => r.CopyId == dto.CopyId && !r.IsPickedUp && !r.IsCancelled);
            if (existingReservation)
                throw new ApiException("На этот экземпляр уже есть активное бронирование", 400);

            var reservation = new BookReservation
            {
                CopyId = dto.CopyId,
                ReaderId = dto.ReaderId,
                ReservedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(3),
                IsPickedUp = false,
                IsCancelled = false
            };
            _db.BookReservations.Add(reservation);

            copy.Status = BookCopyStatus.Reserved;
            reader.ReservationCount++;

            await _db.SaveChangesAsync();

            return new GetReservationResponse
            {
                Id = reservation.Id,
                CopyId = reservation.CopyId,
                ReaderId = reservation.ReaderId,
                ReservedAt = reservation.ReservedAt,
                ExpiresAt = reservation.ExpiresAt,
                IsPickedUp = reservation.IsPickedUp,
                IsCancelled = reservation.IsCancelled
            };
        }

        public async Task<List<GetReservationResponse>> GetActiveReservationsByReader(int readerId)
        {
            await CancelExpiredReservations();

            return await _db.BookReservations
                .Include(r => r.Copy)
                    .ThenInclude(c => c.Book)
                .Where(r => r.ReaderId == readerId && !r.IsPickedUp && !r.IsCancelled)
                .Select(r => new GetReservationResponse
                {
                    Id = r.Id,
                    CopyId = r.CopyId,
                    ReaderId = r.ReaderId,
                    ReservedAt = r.ReservedAt,
                    ExpiresAt = r.ExpiresAt,
                    IsPickedUp = r.IsPickedUp,
                    IsCancelled = r.IsCancelled
                })
                .ToListAsync();
        }

        public async Task CancelExpiredReservations()
        {
            var expired = await _db.BookReservations
                .Include(r => r.Copy)
                .Include(r => r.Reader)
                .Where(r => !r.IsPickedUp && !r.IsCancelled && r.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            foreach (var r in expired)
            {
                r.IsCancelled = true;
                if (r.Copy != null)
                    r.Copy.Status = BookCopyStatus.Available;
                if (r.Reader != null && r.Reader.ReservationCount > 0)
                    r.Reader.ReservationCount--;
            }

            if (expired.Count > 0)
                await _db.SaveChangesAsync();
        }
    }
}
