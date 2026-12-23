using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Remp.Models.Entities;
using Remp.Common.Exceptions;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using Microsoft.Identity.Client;
using MongoDB.Bson.Serialization.Serializers;
using DnsClient.Protocol;
using SharpCompress.Compressors.ZStandard.Unsafe;

namespace Remp.Service.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    public UserService(UserManager<User> userManager, IMapper mapper)
    {
        _userManager = userManager;
        _mapper = mapper;
    }
    public async Task<UserProfileResponseDto> GetCurrentUserAsync(string userId)
    {
        var user = await _userManager.Users
            .Include(u => u.Agent)
            .Include(u => u.PhotographyCompany)
            .FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null || user.IsDeleted)
        {
            throw new NotFoundException("User not found.");
        }
        var roles = await _userManager.GetRolesAsync(user);
        var result = _mapper.Map<UserProfileResponseDto>(user);
        result.Role = roles.FirstOrDefault() ?? string.Empty;
        return result;
    }
}
