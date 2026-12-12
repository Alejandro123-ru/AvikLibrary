using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("/api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        /// <summary>
        /// Заглушка для списка учётных записей.
        /// Реализуйте здесь получение пользователей из БД.
        /// </summary>
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(new List<object>());
        }

        /// <summary>
        /// Заглушка для получения пользователя по ID.
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            return NotFound(new { error = "Пользователь не найден" });
        }
    }
}
