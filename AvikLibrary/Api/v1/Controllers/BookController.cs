using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static AvikLibrary.Api.v1.dto.Pagination;

namespace AvikLibrary.Api.v1.Controllers
{
    public class BookController
    {
        private IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<PagedResult<GetBookResponse>>
    }
}
