using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Remp.Common.Exceptions;
using Remp.Models.Entities;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;

namespace Remp.Service.Services;

public class AgentService : IAgentService
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;

    public AgentService(UserManager<User> userManager, IMapper mapper)
    {
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<UserProfileResponseDto> FindByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new BadRequestException("Email is required.");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || user.IsDeleted || !await _userManager.IsInRoleAsync(user, "Agent"))
        {
            throw new NotFoundException("Agent not found.");
        }

        var agentUser = await _userManager.Users
            .Include(u => u.Agent)
            .FirstAsync(u => u.Id == user.Id);

        var result = _mapper.Map<UserProfileResponseDto>(agentUser);
        result.Role = "Agent";
        return result;


    }
}
