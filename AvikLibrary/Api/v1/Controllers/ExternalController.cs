using AvikLibrary.Core.Models.External;
using AvikLibrary.Core.Services.ForApi;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("/api/external")]
    [Authorize]
    public class ExternalController : ControllerBase
    {
        private readonly ILibraryClient _client;
        private readonly ExternalDataContext _cache;

        public ExternalController(ILibraryClient client, ExternalDataContext cache)
        {
            _client = client;
            _cache = cache;
        }

        /// <summary>
        /// Статус последней синхронизации с внешним API.
        /// </summary>
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                IsSynced = _cache.IsSynced,
                LastSyncedAt = _cache.LastSyncedAt,
                LastError = _cache.LastError,
                SubjectsCount = _cache.Subjects.Count,
                GroupsCount = _cache.Groups.Count,
                StudentsCount = _cache.Students.Count,
                UsersCount = _cache.Users.Count
            });
        }

        /// <summary>
        /// Принудительный запуск синхронизации внешних данных (только для библиотекаря).
        /// </summary>
        [HttpPost("sync")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> SyncNow(CancellationToken ct)
        {
            try
            {
                var subjects = (await _client.GetSubjectsAsync(ct)).ToList();
                var groups = (await _client.GetGroupsAsync(null, ct)).ToList();

                var students = new List<ExternalStudentDto>();
                foreach (var group in groups)
                {
                    try
                    {
                        var groupStudents = (await _client.GetGroupStudentsAsync(group.Id, ct)).ToList();
                        students.AddRange(groupStudents);
                    }
                    catch
                    {
                        // пропускаем группу, если не удалось получить студентов
                    }
                }

                var users = (await _client.GetAdminUsersAsync(ct)).ToList();

                _cache.Subjects = subjects;
                _cache.Groups = groups;
                _cache.Students = students;
                _cache.Users = users;
                _cache.LastSyncedAt = DateTime.UtcNow;
                _cache.IsSynced = true;
                _cache.LastError = null;

                return Ok(new
                {
                    Message = "Синхронизация выполнена успешно",
                    LastSyncedAt = _cache.LastSyncedAt,
                    SubjectsCount = subjects.Count,
                    GroupsCount = groups.Count,
                    StudentsCount = students.Count,
                    UsersCount = users.Count
                });
            }
            catch (Exception ex)
            {
                _cache.LastError = ex.Message;
                _cache.IsSynced = false;
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
