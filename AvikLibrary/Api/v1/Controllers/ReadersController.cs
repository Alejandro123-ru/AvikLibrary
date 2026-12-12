using AvikLibrary.Api.v1.dto.Reader;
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
    public class ReadersController : ControllerBase
    {
        private readonly IReaderService _service;

        public ReadersController(IReaderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var readers = await _service.GetAllReaders();
            return Ok(readers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reader = await _service.GetReaderById(id);
            if (reader == null)
                throw new ApiException($"Читатель с id {id} не найден", 404);
            return Ok(reader);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReader dto)
        {
            DtoValidator.ValidateCreateReader(dto);
            await _service.CreateReader(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateReader dto)
        {
            DtoValidator.ValidateUpdateReader(dto);
            await _service.UpdateReader(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteReader(id);
            return Ok();
        }
    }
}