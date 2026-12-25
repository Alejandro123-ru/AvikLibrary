using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using AvikLibrary.Core.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookCopiesController : ControllerBase
    {
        private readonly IBookCopyService _service;

        public BookCopiesController(IBookCopyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var copies = await _service.GetAllCopies();
            return Ok(copies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var copy = await _service.GetCopyById(id);
            if (copy == null)
                throw new ApiException($"Экземпляр с id {id} не найден", 404);
            return Ok(copy);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookCopy dto)
        {
            DtoValidator.ValidateCreateBookCopy(dto);
            await _service.CreateCopy(dto);
            return Ok();
        }

        [HttpPost("batch")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> CreateBatch([FromBody] CreateBookCopiesBatch dto)
        {
            DtoValidator.ValidateCreateBookCopiesBatch(dto);
            await _service.CreateCopiesBatch(dto);
            return Ok();
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateBookCopyStatus dto)
        {
            DtoValidator.ValidateUpdateBookCopyStatus(dto);
            await _service.UpdateCopyStatus(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCopy(id);
            return Ok();
        }
    }
}