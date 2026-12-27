using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Remp.Common.Exceptions;
using Remp.Common.Responses;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;

namespace Remp.API.Controllers;

[Route("api/listings")]
[ApiController]
[Authorize]
public class ListingCasesController : ControllerBase
{
    private readonly IListingCaseService _listingCaseService;
    public ListingCasesController(IListingCaseService listingCaseService)
    {
        _listingCaseService = listingCaseService;
    }

    [HttpPost]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> Create([FromBody] CreateListingCaseRequestDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedException("Invalid token.");

        var data = await _listingCaseService.CreateAsync(userId, dto);
        var response = new ApiResponse<ListingCaseResponseDto>
        {
            Success = true,
            Message = "Listing Created.",
            Data = data
        };
        return StatusCode(StatusCodes.Status201Created, response);
    }

}

