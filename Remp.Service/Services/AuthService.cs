using AutoMapper;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using Remp.Models.Entities;
using Remp.Common.Exceptions;

namespace Remp.Service.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IMapper _mapper;

    public AuthService(UserManager<User> userManager, IValidator<RegisterRequestDto> registorValidator, IMapper mapper)
    {
        _userManager = userManager;
        _registerValidator = registorValidator;
        _mapper = mapper;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var validation = await _registerValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            var errors = string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
            throw new BadRequestException(errors);
        }

        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null)
        {
            throw new BadRequestException("Email is already registered.");
        }

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            Agent = new Agent
            {
                AgentFirstName = dto.FirstName,
                AgentLastName = dto.LastName,
                CompanyName = dto.CompanyName
            }
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var erros = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(erros);
        }

        await _userManager.AddToRoleAsync(user, "Agent");

        return _mapper.Map<RegisterResponseDto>(user);
    }
}


