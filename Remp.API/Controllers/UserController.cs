using Microsoft.AspNetCore.Mvc;
using Remp.Common.Exceptions;
using Remp.Common.Responses;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Remp.Common.Pagination;

namespace Remp.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("Invalid token");

            var data = await _userService.GetCurrentUserAsync(userId);
            var response = new ApiResponse<UserProfileResponseDto>
            {
                Success = true,
                Message = "User profile retrieved.",
                Data = data
            };
            return Ok(response);
        }

        [HttpGet]
        [Authorize(Roles = "PhotographyCompany")]
        public async Task<IActionResult> GetAll([FromQuery] PaginationQuery query)
        {
            var data = await _userService.GetUsersAsync(query);
            var response = new ApiResponse<PagedResult<UserProfileResponseDto>>
            {
                Success = true,
                Message = "All users profile retrieved.",
                Data = data
            };
            return Ok(response);
        }
    }
}
