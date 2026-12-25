using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetBooksRequest request)
        {
            var books = await _service.GetAllBooks(request.Page, request.PageSize, request.Search);
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _service.GetBookById(id);
            return Ok(book);
        }

        [HttpPost]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Create([FromBody] CreateBook dto)
        {
            DtoValidator.ValidateCreateBook(dto);
            await _service.CreateBook(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBook dto)
        {
            DtoValidator.ValidateUpdateBook(dto);
            await _service.UpdateBook(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteBook(id);
            return Ok();
        }
    }
}