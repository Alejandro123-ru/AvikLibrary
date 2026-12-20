using AvikLibrary.Core.Data;
using AvikLibrary.Core.Models;
using AvikLibrary.Core.Models.External;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AvikLibrary.Core.Services.ForApi
{
    public class ExternalDataSyncService : BackgroundService
    {
        private readonly IExternalLibraryClient _client;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExternalDataSyncService> _logger;
        private readonly ExternalDataContext _cache;
        private readonly TimeSpan _syncInterval;
        private readonly Dictionary<string, int> _roleMappings;

        public ExternalDataSyncService(
            IExternalLibraryClient client,
            IServiceScopeFactory scopeFactory,
            ILogger<ExternalDataSyncService> logger,
            ExternalDataContext cache,
            IConfiguration config)
        {
            _client = client;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _cache = cache;

            var hours = config.GetValue("ExternalApi:SyncIntervalHours", 24);
            _syncInterval = TimeSpan.FromHours(hours);

            // Загрузка маппинга ролей: string (внешняя роль) → int (внутренняя роль библиотеки)
            _roleMappings = config.GetSection("RoleMappings").Get<Dictionary<string, int>>()
                ?? new Dictionary<string, int>
                {
                    ["Admin"] = 0,
                    ["Officer"] = 2,
                    ["Applicant"] = 1
                };

            _logger.LogInformation("Загружено маппингов ролей: {Count}", _roleMappings.Count);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Первая синхронизация сразу при старте
            _logger.LogInformation("Запуск первичной синхронизации внешних данных...");
            await SyncOnceAsync(stoppingToken);

            // Повтор каждые N часов
            using var timer = new PeriodicTimer(_syncInterval);
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                _logger.LogInformation("Запуск плановой синхронизации внешних данных...");
                await SyncOnceAsync(stoppingToken);
            }
        }

        private async Task SyncOnceAsync(CancellationToken ct)
        {
            try
            {
                // 1. Предметы → Disciplines
                var subjects = (await _client.GetSubjectsAsync(ct)).ToList();
                _logger.LogInformation("Получено предметов: {Count}", subjects.Count);
                await SyncDisciplinesAsync(subjects, ct);

                // 2. Группы → Groups
                var groups = (await _client.GetGroupsAsync(null, ct)).ToList();
                _logger.LogInformation("Получено групп: {Count}", groups.Count);
                await SyncGroupsAsync(groups, ct);

                // 3. Студенты каждой группы → Readers
                var students = new List<ExternalStudentDto>();
                foreach (var group in groups)
                {
                    try
                    {
                        var groupStudents = (await _client.GetGroupStudentsAsync(group.Id, ct)).ToList();
                        students.AddRange(groupStudents);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Не удалось получить студентов группы {GroupId}", group.Id);
                    }
                }
                _logger.LogInformation("Получено студентов: {Count}", students.Count);
                await SyncReadersAsync(students, groups, ct);

                // 4. Пользователи (Admin endpoint) → Users
                var users = (await _client.GetAdminUsersAsync(ct)).ToList();
                _logger.LogInformation("Получено пользователей: {Count}", users.Count);
                await SyncUsersAsync(users, ct);

                _cache.Subjects = subjects;
                _cache.Groups = groups;
                _cache.Students = students;
                _cache.Users = users;
                _cache.LastSyncedAt = DateTime.UtcNow;
                _cache.IsSynced = true;
                _cache.LastError = null;

                _logger.LogInformation("Синхронизация завершена успешно в {Time}", _cache.LastSyncedAt);
            }
            catch (Exception ex)
            {
                _cache.LastError = ex.Message;
                _cache.IsSynced = false;
                _logger.LogError(ex, "Ошибка при синхронизации внешних данных: {Message}", ex.Message);
            }
        }

        private async Task SyncDisciplinesAsync(List<ExternalSubjectDto> subjects, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            foreach (var subject in subjects)
            {
                if (string.IsNullOrWhiteSpace(subject.Name)) continue;

                var existing = await db.Disciplines
                    .FirstOrDefaultAsync(d => d.Name == subject.Name, ct);

                if (existing != null)
                {
                    existing.Speciality = subject.Code ?? existing.Speciality;
                }
                else
                {
                    db.Disciplines.Add(new Discipline
                    {
                        Name = subject.Name,
                        Speciality = subject.Code ?? string.Empty
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        private async Task SyncGroupsAsync(List<ExternalGroupDto> groups, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            foreach (var group in groups)
            {
                if (string.IsNullOrWhiteSpace(group.Name)) continue;

                var existing = await db.Groups
                    .FirstOrDefaultAsync(g => g.Name == group.Name, ct);

                if (existing != null)
                {
                    existing.Speciality = group.SubjectCode ?? existing.Speciality;
                }
                else
                {
                    db.Groups.Add(new Group
                    {
                        Name = group.Name,
                        Speciality = group.SubjectCode ?? string.Empty
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        private async Task SyncReadersAsync(List<ExternalStudentDto> students, List<ExternalGroupDto> groups, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Загружаем все группы один раз для маппинга по имени
            var allGroups = await db.Groups.ToListAsync(ct);

            foreach (var student in students)
            {
                if (string.IsNullOrWhiteSpace(student.FullName)) continue;

                // Группа обязательна — если не найдена по имени, пропускаем студента
                var group = string.IsNullOrWhiteSpace(student.GroupName)
                    ? null
                    : allGroups.FirstOrDefault(g => g.Name == student.GroupName);
                if (group == null) continue;

                // TicketNumber — используем email, если есть, иначе генерируем
                var ticketNumber = !string.IsNullOrWhiteSpace(student.Email)
                    ? student.Email
                    : $"STUDENT-{student.Id}";

                var existing = await db.Readers
                    .FirstOrDefaultAsync(r => r.TicketNumber == ticketNumber, ct);

                if (existing != null)
                {
                    existing.FullName = student.FullName;
                    existing.Category = "student";
                    existing.GroupId = group.Id;
                    existing.Phone = student.Phone;
                    existing.Email = student.Email;
                    existing.IsActive = student.IsStudent;
                }
                else
                {
                    db.Readers.Add(new Reader
                    {
                        TicketNumber = ticketNumber,
                        FullName = student.FullName,
                        Category = "student",
                        GroupId = group.Id,
                        Phone = student.Phone,
                        Email = student.Email,
                        RegisteredAt = DateTime.UtcNow,
                        IsActive = student.IsStudent
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        private async Task SyncUsersAsync(List<ExternalUserDto> users, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.Email)) continue;

                var role = MapRole(user.Role);

                var existing = await db.Users
                    .FirstOrDefaultAsync(u => u.Login == user.Email, ct);

                if (existing != null)
                {
                    existing.Role = role;
                    existing.FirstName = ParseFirstName(user.FullName);
                    existing.LastName = ParseLastName(user.FullName);
                }
                else
                {
                    // Читатель по email, если студент
                    int? readerId = null;
                    if (user.IsStudent == true && !string.IsNullOrWhiteSpace(user.Email))
                    {
                        var reader = await db.Readers
                            .FirstOrDefaultAsync(r => r.Email == user.Email || r.TicketNumber == user.Email, ct);
                        readerId = reader?.Id;
                    }

                    db.Users.Add(new User
                    {
                        Login = user.Email,
                        PasswordHash = "", // Admin endpoint не возвращает хеш — пароль нужно сбросить через UI
                        FirstName = ParseFirstName(user.FullName),
                        LastName = ParseLastName(user.FullName),
                        Role = role,
                        ReaderId = readerId
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        private UserRole MapRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return UserRole.Student;

            if (_roleMappings.TryGetValue(role, out var internalRole))
                return (UserRole)internalRole;

            _logger.LogWarning("Роль '{Role}' не найдена в маппинге, используется значение по умолчанию (Student)", role);
            return UserRole.Student;
        }

        private static string ParseFirstName(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : string.Empty;
        }

        private static string ParseLastName(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 ? parts[1] : string.Empty;
        }
    }
}
