using AvikLibrary.Api.v1.dto.Ai;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("/api/ai")]
    [Authorize]
    public class AiController : ControllerBase
    {
        /// <summary>
        /// Заглушка для интеграции с ИИ.
        /// Реализуйте здесь вызов к вашей модели (OpenAI, YandexGPT и т.д.).
        /// </summary>
        [HttpPost("ask")]
        public IActionResult Ask([FromBody] AiAskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest(new { error = "Вопрос не указан" });

            // TODO: Здесь должна быть логика вызова к ИИ-модели с контекстом книги.
            // Пример ответа-заглушки:
            var answer = $"Это заглушка ответа ИИ на вопрос \"{request.Question}\" о книге с ID {request.BookId}. " +
                         "Реализуйте здесь подключение к вашей модели ИИ.";

            return Ok(new { answer });
        }
    }

    public class AiAskRequest
    {
        public int BookId { get; set; }
        public string Question { get; set; } = string.Empty;
    }

    public class AiAskResponse
    {
        public string Answer { get; set; } = string.Empty;
    }
}
