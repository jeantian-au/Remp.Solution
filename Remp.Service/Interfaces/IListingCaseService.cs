using Remp.Common.Pagination;
using Remp.Service.DTOs;

namespace Remp.Service.Interfaces;

public interface IListingCaseService
{
    Task<ListingCaseResponseDto> CreateAsync(string userId, CreateListingCaseRequestDto dto);
    Task<ListingCaseDetailsResponseDto> GetByIdAsync(int id, string userId, string role);
    Task<PagedResult<ListingCaseResponseDto>> GetListAsync(ListingCaseQuery query, string userId, string role);
    Task<ListingCaseResponseDto> UpdateAsync(int id, string userId, UpdateListingCaseRequestDto dto);
    Task DeleteAsync(int id, string userId);
    Task<ListingCaseResponseDto> UpdateStatusAsync(int id, string userId, UpdateListingCaseStatusRequestDto dto);
    Task AssignAgentAsync(int id, string companyId, string agentId);
    Task<CaseContactResponseDto> AddContactAsync(int di, string agentId, CreateCaseContactRequestDto dto);
    Task<List<CaseContactResponseDto>> GetContactsAsync(int id, string useId, string role);
}
