using AvikLibrary.Api.v1.dto.Profile;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProfileController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Возвращает профиль текущего авторизованного пользователя.
        /// Идентификация по claim nameid (Users.Id) из JWT-токена.
        /// </summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            // Получаем Users.Id из claim nameid JWT-токена
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized(new { error = "Невозможно определить пользователя из токена." });

            // Загружаем пользователя с связанными данными читателя и группы
            var user = await _db.Users
                .Include(u => u.Reader)
                    .ThenInclude(r => r!.Group)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound(new { error = "Пользователь не найден." });

            Console.WriteLine($"[ProfileController] UserId={userId}, Role={user.Role}, ReaderId={user.ReaderId}, Reader is null: {user.Reader == null}");

            // Формируем ФИО
            var fullName = $"{user.LastName} {user.FirstName}";
            if (!string.IsNullOrWhiteSpace(user.MiddleName))
                fullName += $" {user.MiddleName}";

            // Определяем название роли
            var roleName = user.Role switch
            {
                UserRole.Librarian => "Библиотекарь",
                UserRole.Student => "Студент",
                UserRole.Teacher => "Преподаватель",
                _ => "Пользователь"
            };

            var response = new GetProfileResponse
            {
                UserId = user.Id,
                Login = user.Login,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                FullName = fullName,
                Role = (int)user.Role,
                RoleName = roleName
            };

            // === Данные читателя (если привязан Reader) ===
            if (user.Reader != null)
            {
                response.ReaderId = user.Reader.Id;
                response.TicketNumber = user.Reader.TicketNumber;
                response.ReaderFullName = user.Reader.FullName;
                response.Category = user.Reader.Category;
                response.GroupName = user.Reader.Group?.Name;
                response.Email = user.Reader.Email;
                response.Phone = user.Reader.Phone;
                response.RegisteredAt = user.Reader.RegisteredAt;
                response.IsActive = user.Reader.IsActive;
                response.ReservationCount = user.Reader.ReservationCount;
            }

            // === Статистика и текущие аренды в зависимости от роли ===
            var userRole = (int)user.Role;

            if (userRole == (int)UserRole.Librarian)
            {
                // Библиотекарь: количество рассмотренных заявок на пополнение
                response.Statistics.RequestsReviewedTotal = await _db.BookReplenishmentRequests
                    .CountAsync(r => r.IsReviewed);
            }
            else if (userRole == (int)UserRole.Student || userRole == (int)UserRole.Teacher)
            {
                Console.WriteLine($"[ProfileController] Student/Teacher block entered. ReaderId={user.Reader?.Id}");
                if (user.Reader != null)
                {
                    // Все книги, которые брал читатель (история выдач)
                    var allLoans = await _db.Loans
                        .Include(l => l.Copy)
                            .ThenInclude(c => c!.Book)
                        .Where(l => l.ReaderId == user.Reader.Id)
                        .ToListAsync();

                    Console.WriteLine($"[ProfileController] All loans for reader {user.Reader.Id}: count={allLoans.Count}");

                    response.Statistics.BooksTakenTotal = allLoans.Count;
                    response.Statistics.BooksOverdueTotal = allLoans
                        .Count(l => l.ReturnDate != null && l.ReturnDate > l.DueDate);

                    // Популярная дисциплина: по книгам, которые брал читатель
                    // Получаем ID всех книг из выдач читателя
                    var borrowedBookIds = allLoans
                        .Select(l => l.Copy?.BookId)
                        .Where(id => id.HasValue)
                        .Distinct()
                        .ToList();

                    var disciplineCounts = await _db.BookDisciplines
                        .Include(bd => bd.Discipline)
                        .Where(bd => borrowedBookIds.Contains(bd.BookId))
                        .GroupBy(bd => bd.Discipline!.Name)
                        .Where(g => g.Key != null)
                        .OrderByDescending(g => g.Count())
                        .Select(g => new { Name = g.Key!, Count = g.Count() })
                        .FirstOrDefaultAsync();

                    response.Statistics.PopularDiscipline = disciplineCounts?.Name;

                    // Текущие аренды (где ReturnDate == null)
                    var activeLoans = await _db.Loans
                        .Include(l => l.Copy)
                            .ThenInclude(c => c!.Book)
                        .Where(l => l.ReaderId == user.Reader.Id && l.ReturnDate == null)
                        .ToListAsync();

                    Console.WriteLine($"[ProfileController] Active loans for reader {user.Reader.Id}: count={activeLoans.Count}");

                    response.ActiveLoans = activeLoans.Select(l => new ProfileLoanDto
                    {
                        LoanId = l.Id,
                        BookCopyId = l.CopyId,
                        BookTitle = l.Copy?.Book?.Title ?? string.Empty,
                        InventoryNumber = l.Copy?.InventoryNumber.ToString() ?? string.Empty,
                        LoanDate = l.LoanDate,
                        DueDate = l.DueDate,
                        Status = DateTime.UtcNow > l.DueDate ? "overdue" : "active",
                        FineAmount = null // логика штрафов реализуется отдельно
                    }).ToList();
                }
            }

            if (userRole == (int)UserRole.Teacher)
            {
                // Преподаватель: количество созданных заявок на пополнение
                response.Statistics.RequestsCreatedTotal = await _db.BookReplenishmentRequests
                    .CountAsync(r => r.TeacherId == userId);
            }

            return Ok(response);
        }
    }
}
