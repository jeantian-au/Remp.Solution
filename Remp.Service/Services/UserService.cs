using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Remp.Models.Entities;
using Remp.Common.Exceptions;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using FluentValidation;
using Remp.Common.Pagination;

namespace Remp.Service.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly IValidator<PaginationQuery> _validator;

    public UserService(UserManager<User> userManager, IMapper mapper, IValidator<PaginationQuery> validator)
    {
        _userManager = userManager;
        _mapper = mapper;
        _validator = validator;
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

    public async Task<PagedResult<UserProfileResponseDto>> GetUsersAsync(PaginationQuery query)
    {
        var validation = await _validator.ValidateAsync(query);
        if (!validation.IsValid)
        {
            var errors = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
            throw new BadRequestException(errors);
        }

        var users = _userManager.Users.Where(u => !u.IsDeleted);
        var totalCount = await users.CountAsync();
        var pageUsers = await users
            .Include(u => u.Agent)
            .Include(u => u.PhotographyCompany)
            .OrderBy(u => u.Email)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        var items = new List<UserProfileResponseDto>();
        foreach (var user in pageUsers)
        {
            var dto = _mapper.Map<UserProfileResponseDto>(user);
            dto.Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
            items.Add(dto);
        }

        return new PagedResult<UserProfileResponseDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };

    }
}
