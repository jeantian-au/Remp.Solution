using Remp.Models.Entities;

namespace Remp.Repository.Interfaces;

public interface IAgentRepository
{
    Task<bool> IsInCompanyAsync(string agentId, string companyId);
    Task AddToCompanyAsync(AgentPhotographyCompany link);
    Task SaveChangesAsync();
    IQueryable<Agent> QueryByCompany(string companyId);
}
