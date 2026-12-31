using Remp.Common.Pagination;
using Remp.Service.DTOs;

namespace Remp.Service.Interfaces;

public interface IAgentService
{
    Task<UserProfileResponseDto> FindByEmailAsync(string email);
    Task AddToCompanyAsync(string companyId, string agentId);
    Task<PagedResult<AgentSummaryResponseDto>> GetCompanyAgentsAsync(string companyId, PaginationQuery query);
}
