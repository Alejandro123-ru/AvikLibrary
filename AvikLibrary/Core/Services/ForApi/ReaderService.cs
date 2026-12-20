using AvikLibrary.Api.v1.dto.Reader;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class ReaderService : IReaderService
    {
        private readonly AppDbContext _db;

        public ReaderService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<GetReaderResponse>> GetAllReaders()
        {
            return await _db.Readers
                .Include(r => r.Group)
                .Select(r => MapToResponse(r))
                .ToListAsync();
        }

        public async Task<GetReaderResponse?> GetReaderById(int id)
        {
            var r = await _db.Readers.Include(r => r.Group).FirstOrDefaultAsync(r => r.Id == id);
            if (r == null) return null;
            return MapToResponse(r);
        }

        public async Task CreateReader(CreateReader dto)
        {
            var exists = await _db.Readers.AnyAsync(r => r.TicketNumber == dto.TicketNumber);
            if (exists)
                throw new ApiException("Читатель с таким билетом уже существует", 400);

            var reader = new Reader
            {
                TicketNumber = dto.TicketNumber,
                FullName = dto.FullName,
                Category = dto.Category,
                GroupId = dto.GroupId ?? 0,
                Phone = dto.Phone,
                Email = dto.Email,
                RegisteredAt = DateTime.UtcNow,
                IsActive = true
            };
            _db.Readers.Add(reader);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateReader(int id, UpdateReader dto)
        {
            var reader = await _db.Readers.FindAsync(id);
            if (reader == null)
                throw new ApiException("Читатель не найден", 404);

            reader.FullName = dto.FullName;
            reader.Category = dto.Category;
            reader.GroupId = dto.GroupId ?? 0;
            reader.Phone = dto.Phone;
            reader.Email = dto.Email;
            reader.IsActive = dto.IsActive;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteReader(int id)
        {
            var reader = await _db.Readers.FindAsync(id);
            if (reader == null)
                throw new ApiException("Читатель не найден", 404);

            _db.Readers.Remove(reader);
            await _db.SaveChangesAsync();
        }

        private static GetReaderResponse MapToResponse(Reader r) => new()
        {
            Id = r.Id,
            TicketNumber = r.TicketNumber,
            FullName = r.FullName,
            Category = r.Category,
            GroupId = r.GroupId,
            GroupName = r.Group != null ? r.Group.Name : null,
            Phone = r.Phone,
            Email = r.Email,
            RegisteredAt = r.RegisteredAt,
            IsActive = r.IsActive
        };
    }
}