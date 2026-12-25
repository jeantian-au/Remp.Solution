using AutoMapper;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using Remp.Models.Entities;
using Remp.Common.Exceptions;
using Remp.Repository.Interfaces;
using DnsClient.Internal;
using Remp.DataAccess.Collections;
using Microsoft.Extensions.Logging;
namespace Remp.Service.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly IValidator<ChangePasswordRequestDto> _changePasswordValidator;
    private readonly IMapper _mapper;
    private readonly ITokenService _tokenService;
    private readonly IAuditLogRepository _auditLog;
    private readonly ILogger<AuthService> _Logger;

    public AuthService(UserManager<User> userManager, IValidator<RegisterRequestDto> registerValidator,
                    IMapper mapper, IValidator<LoginRequestDto> loginValidator,
                    IValidator<ChangePasswordRequestDto> changePasswordValidator, ITokenService tokenService,
                    IAuditLogRepository auditLog, ILogger<AuthService> logger)

    {
        _userManager = userManager;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _changePasswordValidator = changePasswordValidator;
        _tokenService = tokenService;
        _mapper = mapper;
        _auditLog = auditLog;
        _Logger = logger;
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
        await LogActivityAsync(user.Id, user.Email!, "Registered");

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
            await LogActivityAsync(user?.Id, dto.Email, "LoginFailed");
            throw new UnauthorizedException("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _tokenService.CreateToken(user, roles);

        await LogActivityAsync(user.Id, user.Email!, "LoginSuccess");

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? string.Empty
        };
    }
    public async Task LogActivityAsync(string? userId, string email, string action, string? detail = null)
    {
        try
        {
            await _auditLog.LogUserActivityAsync(new UserActivityLog
            {
                UserId = userId,
                Email = email,
                Action = action,
                Detail = detail
            });
        }
        catch (Exception ex)
        {
            _Logger.LogWarning(ex, "Failed to write audit log for {Action}", action);
        }
    }

    public async Task ChangePasswordAsync(string userId, ChangePasswordRequestDto dto)
    {
        var validation = await _changePasswordValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            throw new NotFoundException("User not found.");
        }
        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            await LogActivityAsync(user.Id, user.Email!, "PasswordChangeFailed");
            throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }
        await LogActivityAsync(user.Id, user.Email!, "PasswordChanged");
    }
}




