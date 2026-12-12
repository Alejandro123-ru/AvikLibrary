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
        public async Task<LoginResponse> LoginAsync([FromBody] LoginRequest request) 
            => await _authService.LoginAsync(request);


        [HttpGet]
        [Route("refresh")]
        public async Task<RefreshResponse> RefreshAsync([FromBody] RefreshRequest request)
        {

            return await _authService.RefreshAsync(request);
        }
           
        
    }
}
