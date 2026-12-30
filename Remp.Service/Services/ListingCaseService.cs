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
using Remp.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Remp.Service.Services;

public class ListingCaseService : IListingCaseService
{
    private static readonly Dictionary<ListingCaseStatus, ListingCaseStatus> AllowedNextStatus = new()
    {
        [ListingCaseStatus.Created] = ListingCaseStatus.Pending,
        [ListingCaseStatus.Pending] = ListingCaseStatus.Delivered,
    };
    private readonly IListingCaseRepository _listingCaseRepository;
    private readonly IAuditLogRepository _auditLog;
    private readonly IValidator<CreateListingCaseRequestDto> _createValidator;
    private readonly IMapper _mapper;
    private readonly ILogger<ListingCaseService> _logger;
    private readonly IValidator<ListingCaseQuery> _queryValidator;
    private readonly IValidator<UpdateListingCaseRequestDto> _updateValidator;
    private readonly IValidator<UpdateListingCaseStatusRequestDto> _statusValidator;

    public ListingCaseService(IListingCaseRepository listingCaseRepository, IAuditLogRepository auditLog,
        IValidator<CreateListingCaseRequestDto> createValidator, IMapper mapper,
        ILogger<ListingCaseService> logger, IValidator<ListingCaseQuery> queryValidator,
        IValidator<UpdateListingCaseRequestDto> updateValidator,
        IValidator<UpdateListingCaseStatusRequestDto> statusValidator)
    {
        _listingCaseRepository = listingCaseRepository;
        _auditLog = auditLog;
        _createValidator = createValidator;
        _mapper = mapper;
        _logger = logger;
        _queryValidator = queryValidator;
        _updateValidator = updateValidator;
        _statusValidator = statusValidator;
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

    public async Task<PagedResult<ListingCaseResponseDto>> GetListAsync(ListingCaseQuery query, string userId, string role)
    {
        var validation = await _queryValidator.ValidateAsync(query);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }
        var listings = _listingCaseRepository.Query();
        listings = role == "PhotographyCompany"
            ? listings.Where(l => l.UserId == userId)
            : listings.Where(l => l.AgentListingCases.Any(a => a.AgentId == userId));

        if (query.Status.HasValue)
        {
            listings = listings.Where(l => l.ListingCaseStatus == query.Status.Value);
        }
        if (query.PropertyType.HasValue)
        {
            listings = listings.Where(l => l.PropertyType == query.PropertyType.Value);
        }

        var totalCount = await listings.CountAsync();
        var pageItems = await listings
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<ListingCaseResponseDto>
        {
            Items = _mapper.Map<List<ListingCaseResponseDto>>(pageItems),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ListingCaseResponseDto> UpdateAsync(int id, string userId, UpdateListingCaseRequestDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var listingCase = await _listingCaseRepository.GetByIdAsync(id);
        if (listingCase is null || listingCase.UserId != userId)
        {
            throw new NotFoundException($"Listing case {id} not found.");
        }

        _mapper.Map(dto, listingCase);

        await _listingCaseRepository.SaveChangesAsync();
        await LogCaseHistoryAsync(id, userId, "Updated");

        return _mapper.Map<ListingCaseResponseDto>(listingCase);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var listingCase = await _listingCaseRepository.GetDetailsByIdAsync(id);
        if (listingCase is null || listingCase.UserId != userId)
        {
            throw new NotFoundException($"Listing case {id} not found.");
        }

        listingCase.IsDeleted = true;
        foreach (var media in listingCase.MediaAssets)
        {
            media.IsDeleted = true;
        }
        await _listingCaseRepository.SaveChangesAsync();
        await LogCaseHistoryAsync(id, userId, "Deleted");
    }

    public async Task<ListingCaseResponseDto> UpdateStatusAsync(int id, string userId, UpdateListingCaseStatusRequestDto dto)
    {
        var validation = await _statusValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            throw new BadRequestException(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var listingCase = await _listingCaseRepository.GetByIdAsync(id);
        if (listingCase is null || listingCase.UserId != userId)
        {
            throw new NotFoundException($"Listing case {id} not found.");
        }

        var currentStatus = listingCase.ListingCaseStatus;
        if (!AllowedNextStatus.TryGetValue(currentStatus, out var nextStatus) || nextStatus != dto.Status)
        {
            throw new BadRequestException($"Cannot change status from {currentStatus} to {dto.Status}.");
        }

        listingCase.ListingCaseStatus = dto.Status;
        await _listingCaseRepository.SaveChangesAsync();

        await LogCaseHistoryAsync(id, userId, "StatusChanged", $"{currentStatus} -> {dto.Status}");
        return _mapper.Map<ListingCaseResponseDto>(listingCase);
    }

}
