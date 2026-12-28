using AutoMapper;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Remp.Common.Exceptions;
using Remp.DataAccess.Collections;
using Remp.Models.Entities;
using Remp.Models.Enums;
using Remp.Repository.Interfaces;
using Remp.Service.DTOs;
using Remp.Service.Interfaces;

namespace Remp.Service.Services;

public class ListingCaseService : IListingCaseService
{
    private readonly IListingCaseRepository _listingCaseRepository;
    private readonly IAuditLogRepository _auditLog;
    private readonly IValidator<CreateListingCaseRequestDto> _createValidator;
    private readonly IMapper _mapper;
    private readonly ILogger<ListingCaseService> _logger;

    public ListingCaseService(IListingCaseRepository listingCaseRepository, IAuditLogRepository auditLog,
        IValidator<CreateListingCaseRequestDto> createValidator, IMapper mapper,
        ILogger<ListingCaseService> logger)
    {
        _listingCaseRepository = listingCaseRepository;
        _auditLog = auditLog;
        _createValidator = createValidator;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ListingCaseResponseDto> CreateAsync(string userId, CreateListingCaseRequestDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }
        var listingCase = _mapper.Map<ListingCase>(dto);
        listingCase.UserId = userId;
        listingCase.ListingCaseStatus = ListingCaseStatus.Created;
        listingCase.CreatedAt = DateTime.UtcNow;

        await _listingCaseRepository.AddAsync(listingCase);
        await _listingCaseRepository.SaveChangesAsync();

        await LogCaseHistoryAsync(listingCase.Id, userId, "Created");
        return _mapper.Map<ListingCaseResponseDto>(listingCase);
    }

    public async Task<ListingCaseDetailsResponseDto> GetByIdAsync(int id, string userId, string role)
    {
        var listingCase = await _listingCaseRepository.GetDetailsByIdAsync(id);
        if (listingCase is null || !CanView(listingCase, userId, role))
        {
            throw new NotFoundException($"Listing case {id} not found.");
        }
        return _mapper.Map<ListingCaseDetailsResponseDto>(listingCase);
    }

    private static bool CanView(ListingCase listingCase, string userId, string role) =>
        role == "PhotographyCompany"
            ? listingCase.UserId == userId
            : listingCase.AgentListingCases.Any(a => a.AgentId == userId);

    private async Task LogCaseHistoryAsync(int listingCaseId, string operatorId, string action, string? detail = null)
    {
        try
        {
            await _auditLog.LogCaseHistroyAsync(new CaseHistory
            {
                ListingCaseId = listingCaseId,
                OperatorId = operatorId,
                Action = action,
                Detail = detail
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to write case history for {action}", action);
        }
    }

}
