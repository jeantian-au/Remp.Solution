using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Remp.Common.Exceptions;
using Remp.Common.Pagination;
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
    private string CurrentUserId =>
    User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedException("Invalid token.");

    private string CurrentRole =>
    User.FindFirstValue(ClaimTypes.Role) ?? throw new UnauthorizedException("Invalid token.");
    public ListingCasesController(IListingCaseService listingCaseService)
    {
        _listingCaseService = listingCaseService;
    }

    [HttpPost]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> Create([FromBody] CreateListingCaseRequestDto dto)
    {
        var data = await _listingCaseService.CreateAsync(CurrentUserId, dto);
        var response = new ApiResponse<ListingCaseResponseDto>
        {
            Success = true,
            Message = "Listing Created.",
            Data = data
        };
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, response);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "PhotographyCompany,Agent")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _listingCaseService.GetByIdAsync(id, CurrentUserId, CurrentRole);
        var response = new ApiResponse<ListingCaseDetailsResponseDto>
        {
            Success = true,
            Message = "Listing case retrieved.",
            Data = data
        };
        return Ok(response);
    }

    [HttpGet]
    [Authorize(Roles = "PhotographyCompany,Agent")]
    public async Task<IActionResult> GetList([FromQuery] ListingCaseQuery query)
    {
        var data = await _listingCaseService.GetListAsync(query, CurrentUserId, CurrentRole);
        var response = new ApiResponse<PagedResult<ListingCaseResponseDto>>
        {
            Success = true,
            Message = "Listing cases retrieved.",
            Data = data
        };
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateListingCaseRequestDto dto)
    {
        var data = await _listingCaseService.UpdateAsync(id, CurrentUserId, dto);
        var response = new ApiResponse<ListingCaseResponseDto>
        {
            Success = true,
            Message = "Listing case updated.",
            Data = data
        };
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> Delete(int id)
    {
        await _listingCaseService.DeleteAsync(id, CurrentUserId);
        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Listing case deleted."
        };
        return Ok(response);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateListingCaseStatusRequestDto dto)
    {
        var data = await _listingCaseService.UpdateStatusAsync(id, CurrentUserId, dto);
        var response = new ApiResponse<ListingCaseResponseDto>
        {
            Success = true,
            Message = "Listing case status updated.",
            Data = data
        };
        return Ok(response);
    }

    [HttpPost("{id:int}/agents/{agentId}")]
    [Authorize(Roles = "PhotographyCompany")]
    public async Task<IActionResult> AssignAgent(int id, string agentId)
    {
        await _listingCaseService.AssignAgentAsync(id, CurrentUserId, agentId);
        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Agent assigned to listing."
        };
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{id:int}/contacts")]
    [Authorize(Roles = "Agent")]
    public async Task<IActionResult> AddContact(int id, [FromBody] CreateCaseContactRequestDto dto)
    {
        var data = await _listingCaseService.AddContactAsync(id, CurrentUserId, dto);
        var response = new ApiResponse<CaseContactResponseDto>
        {
            Success = true,
            Message = "Contact added.",
            Data = data
        };
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet("{id:int}/contacts")]
    public async Task<IActionResult> GetContacts(int id)
    {
        var data = await _listingCaseService.GetContactsAsync(id, CurrentUserId, CurrentRole);
        var response = new ApiResponse<List<CaseContactResponseDto>>
        {
            Success = true,
            Message = "Contacts retrieved.",
            Data = data
        };
        return Ok(response);
    }
}

