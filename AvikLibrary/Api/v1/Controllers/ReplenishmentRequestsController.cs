using AvikLibrary.Api.v1.dto.Replenishment;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using AvikLibrary.Core.Services.ForService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReplenishmentRequestsController : ControllerBase
    {
        private readonly IReplenishmentRequestService _service;

        public ReplenishmentRequestsController(IReplenishmentRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            var isLibrarian = roleClaim == "0";
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? teacherId = null;

            if (!isLibrarian && int.TryParse(userIdClaim, out var uid))
                teacherId = uid;

            var requests = await _service.GetAllRequests(teacherId, isLibrarian);
            return Ok(requests);
        }

        [HttpPost]
        [Authorize(Roles = "2")]
        public async Task<IActionResult> Create([FromBody] CreateReplenishmentRequest dto)
        {
            DtoValidator.ValidateCreateReplenishmentRequest(dto);
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var teacherId))
                return Unauthorized();

            var request = await _service.CreateRequest(teacherId, dto);
            return Ok(request);
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "0")]
        public async Task<IActionResult> Review(int id)
        {
            await _service.ReviewRequest(id);
            return Ok();
        }
    }
}
