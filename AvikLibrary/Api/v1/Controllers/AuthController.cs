using AvikLibrary.Api.v1.dto;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AvikLibrary.Api.v1.Controllers
{
    [ApiController]
    [Route("/api/auth")]
    public class AuthController : ControllerBase    
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        //[HttpGet]
        //[Route("register")]
        //public async Task<RegisterDto> RegisterAsync()
        //{

        //}

        [HttpGet]
        [Route("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request) 
            => Ok(await _authService.LoginAsync(request));


        [HttpGet]
        [Route("refresh")]
        public async Task<IActionResult> RefreshAsync([FromBody] RefreshRequest request)
            => Ok(await _authService.RefreshAsync(request));
           
        
    }
}
