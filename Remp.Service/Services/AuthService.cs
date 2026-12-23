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
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IMapper _mapper;

    private readonly ITokenService _tokenService;

    public AuthService(UserManager<User> userManager, IValidator<RegisterRequestDto> registerValidator,
                    IMapper mapper, IValidator<LoginRequestDto> loginValidator, ITokenService tokenService)
    {
        _userManager = userManager;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _tokenService = tokenService;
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

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var validation = await _loginValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || user.IsDeleted || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _tokenService.CreateToken(user, roles);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? string.Empty
        };
    }
}




