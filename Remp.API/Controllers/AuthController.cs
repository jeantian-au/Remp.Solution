using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using Remp.Common.Responses;
using MongoDB.Driver;

namespace Remp.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var data = await _authService.RegisterAsync(dto);
            var response = new ApiResponse<RegisterResponseDto>
            {
                Success = true,
                Message = "Registration successful.",
                Data = data
            };
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var data = await _authService.LoginAsync(dto);
            var response = new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Login successful.",
                Data = data
            };
            return Ok(response);
        }
    }
}
