using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Remp.Common.Exceptions;
using Remp.Common.Pagination;
using Remp.Common.Responses;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;

namespace Remp.API.Controllers
{
    [Route("api/agents")]
    [ApiController]
    [Authorize(Roles = "PhotographyCompany")]
    public class AgentController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAgentService _agentService;
        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedException("Invalid token.");

        public AgentController(IAuthService authService, IAgentService agentService)
        {
            _authService = authService;
            _agentService = agentService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAgentRequestDto dto)
        {
            var data = await _authService.RegisterByCompanyAsync(CurrentUserId, dto);
            var response = new ApiResponse<RegisterResponseDto>
            {
                Success = true,
                Message = "Agent account created. Login details have been sent to the agent's email.",
                Data = data
            };
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        public async Task<IActionResult> FindByEmail([FromQuery] string email)
        {
            var data = await _agentService.FindByEmailAsync(email);
            var response = new ApiResponse<UserProfileResponseDto>
            {
                Success = true,
                Message = "Agent found.",
                Data = data
            };
            return Ok(response);
        }

        [HttpPost("{agentId}/company")]
        public async Task<IActionResult> AddToCompany(string agentId)
        {
            await _agentService.AddToCompanyAsync(CurrentUserId, agentId);
            var response = new ApiResponse<object>
            {
                Success = true,
                Message = "Agent added to your company."
            };
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet("Company")]
        public async Task<IActionResult> GetCompanyAgents([FromQuery] PaginationQuery query)
        {
            var result = await _agentService.GetCompanyAgentsAsync(CurrentUserId, query);
            var response = new ApiResponse<PagedResult<AgentSummaryResponseDto>>
            {
                Success = true,
                Message = "Agents retrieved.",
                Data = result
            };
            return Ok(response);
        }
    }
}
