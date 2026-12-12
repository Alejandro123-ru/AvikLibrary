using AvikLibrary.Api.v1.dto.Loan;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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
                return NotFound($"Выдача с id {id} не найдена");
            return Ok(loan);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLoan dto)
        {
            DtoValidator.ValidateCreateLoan(dto);
            await _service.CreateLoan(dto);
            return Ok();
        }

        [HttpPost("return")]
        public async Task<IActionResult> Return([FromBody] ReturnLoan dto)
        {
            DtoValidator.ValidateReturnLoan(dto);
            await _service.ReturnLoan(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteLoan(id);
            return Ok();
        }
    }
}