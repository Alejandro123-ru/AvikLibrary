using AvikLibrary.Api.v1.dto.Replenishment;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Services.ForApi
{
    public class ReplenishmentRequestService : IReplenishmentRequestService
    {
        private readonly AppDbContext _db;

        public ReplenishmentRequestService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<GetReplenishmentRequestResponse>> GetAllRequests(int? teacherId, bool librarian)
        {
            var query = _db.BookReplenishmentRequests
                .Include(r => r.Teacher)
                .AsQueryable();

            if (!librarian && teacherId.HasValue)
                query = query.Where(r => r.TeacherId == teacherId.Value);

            // Непросмотренные выше просмотренных, затем по дате создания
            return await query
                .OrderBy(r => r.IsReviewed)
                .ThenByDescending(r => r.CreatedAt)
                .Select(r => new GetReplenishmentRequestResponse
                {
                    Id = r.Id,
                    TeacherId = r.TeacherId,
                    Title = r.Title,
                    Message = r.Message,
                    CreatedAt = r.CreatedAt,
                    IsReviewed = r.IsReviewed
                })
                .ToListAsync();
        }

        public async Task<GetReplenishmentRequestResponse> CreateRequest(int teacherId, CreateReplenishmentRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ApiException("Заголовок заявки обязателен", 400);

            var request = new BookReplenishmentRequest
            {
                TeacherId = teacherId,
                Title = dto.Title.Trim(),
                Message = dto.Message?.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsReviewed = false
            };
            _db.BookReplenishmentRequests.Add(request);
            await _db.SaveChangesAsync();

            return new GetReplenishmentRequestResponse
            {
                Id = request.Id,
                TeacherId = request.TeacherId,
                Title = request.Title,
                Message = request.Message,
                CreatedAt = request.CreatedAt,
                IsReviewed = request.IsReviewed
            };
        }

        public async Task ReviewRequest(int id)
        {
            var request = await _db.BookReplenishmentRequests.FindAsync(id);
            if (request == null)
                throw new ApiException("Заявка не найдена", 404);

            request.IsReviewed = true;
            await _db.SaveChangesAsync();
        }
    }
}
