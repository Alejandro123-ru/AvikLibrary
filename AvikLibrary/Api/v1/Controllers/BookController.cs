using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static AvikLibrary.Api.v1.dto.Pagination;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : Controller
    {
        private IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks([FromBody] GetBooksRequest request) => Ok(await _service.GetAllBooks(request.Page, request.PageSize));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id) => Ok(await _service.GetBookById(id));

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBook request)
        {
            await _service.CreateBook(request);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBook request)
        {
            await _service.UpdateBook(id, request);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _service.DeleteBook(id);
            return Ok();
        }
    }
}
