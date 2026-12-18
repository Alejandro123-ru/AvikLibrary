using AvikLibrary.Core.Data;
using AvikLibrary.Core.Services.ForApi;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("/api/ai")]
    [Authorize]
    public class AiController : ControllerBase
    {
        private readonly IAiIntegration _ai;
        private readonly AppDbContext _context;
        private readonly ILogger<AuthService> _logger;


        public AiController(IAiIntegration ai,AppDbContext context , ILogger<AuthService> logger)
        {
            _ai = ai;
            _context = context;
            _logger = logger;
        }


        /// <summary>
        /// Заглушка для интеграции с ИИ.
        /// Реализуйте здесь вызов к вашей модели (OpenAI, YandexGPT и т.д.).
        /// </summary>
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AiAskRequest request)
        {
            var existingBook = await _context.Books.Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == request.BookId);
            if(existingBook is null)          
                return NotFound();

            string systemPrompt = 
                $"Поищи информацию в интернете о книге {existingBook.Title} " +
                $"автора {existingBook.Author.FullName} и кратко (максимум несколько предложений) ответь на вопрос:\n";

            var answer = await _ai.AskGigaChat(systemPrompt + request.Question); //Вопрос нейронке этот системный промпт + пользовательсикй запрос
            return Ok(new AiAskResponse { Answer = answer.choices[0].message.content });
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
