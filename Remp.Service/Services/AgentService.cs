using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Remp.Common.Exceptions;
using Remp.Models.Entities;
using Remp.Repository.Interfaces;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;
using Remp.DataAccess.Collections;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Remp.Common.Pagination;
using Remp.Repository.Repositories;

namespace Remp.Service.Services;

public class AgentService : IAgentService
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly IAgentRepository _agentRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<AgentService> _logger;
    private readonly IValidator<PaginationQuery> _paginationValidator;

    public AgentService(UserManager<User> userManager, IMapper mapper, IAgentRepository agentRepository,
        IAuditLogRepository auditLogRepository, ILogger<AgentService> logger, IValidator<PaginationQuery> paginationValidator)
    {
        _userManager = userManager;
        _mapper = mapper;
        _agentRepository = agentRepository;
        _auditLogRepository = auditLogRepository;
        _logger = logger;
        _paginationValidator = paginationValidator;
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

    public async Task AddToCompanyAsync(string companyId, string agentId)
    {
        var user = await _userManager.FindByIdAsync(agentId);
        if (user is null || user.IsDeleted || !await _userManager.IsInRoleAsync(user, "Agent"))
        {
            throw new NotFoundException("Agent not found.");
        }

        if (await _agentRepository.IsInCompanyAsync(agentId, companyId))
        {
            throw new BadRequestException("Agent is already in your company.");
        }

        await _agentRepository.AddToCompanyAsync(new AgentPhotographyCompany
        {
            AgentId = agentId,
            PhotographyCompanyId = companyId
        });
        await _agentRepository.SaveChangesAsync();
        await LogActivityAsync(user.Id, user.Email!, "AddedToCompany", $"Added by company {companyId}");
    }

    private async Task LogActivityAsync(string? userId, string email, string action, string? detail = null)
    {
        try
        {
            await _auditLogRepository.LogUserActivityAsync(new UserActivityLog
            {
                UserId = userId,
                Email = email,
                Action = action,
                Detail = detail
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to write audit log for {Action}", action);
        }
    }

    public async Task<PagedResult<AgentSummaryResponseDto>> GetCompanyAgentsAsync(string companyId, PaginationQuery query)
    {
        var validation = await _paginationValidator.ValidateAsync(query);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var agents = _agentRepository.QueryByCompany(companyId);

        var totalCount = await agents.CountAsync();
        var pageItems = await agents
            .OrderBy(a => a.AgentLastName)
            .ThenBy(a => a.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<AgentSummaryResponseDto>
        {
            Items = _mapper.Map<List<AgentSummaryResponseDto>>(pageItems),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };

    }
}
