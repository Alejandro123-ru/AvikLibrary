using AvikLibrary.Api.v1.dto.Loan;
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
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoansController(ILoanService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetLoansRequest request)
        {
            var loans = await _service.GetAllLoans(request.Page, request.PageSize, request.ReaderId, request.OverdueOnly);
            return Ok(loans);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _service.GetLoanById(id);
            if (loan == null)
                throw new ApiException($"Выдача с id {id} не найдена", 404);
            return Ok(loan);
        }

        [HttpPost]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Create([FromBody] CreateLoan dto)
        {
            DtoValidator.ValidateCreateLoan(dto);
            await _service.CreateLoan(dto);
            return Ok();
        }

        [HttpPost("return")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Return([FromBody] ReturnLoan dto)
        {
            DtoValidator.ValidateReturnLoan(dto);
            await _service.ReturnLoan(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteLoan(id);
            return Ok();
        }
    }
}