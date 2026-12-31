using Microsoft.EntityFrameworkCore;
using Remp.DataAccess.Data;
using Remp.Models.Entities;
using Remp.Repository.Interfaces;

namespace Remp.Repository.Repositories;

public class AgentRepository : IAgentRepository
{
    private readonly RempDbContext _context;
    public AgentRepository(RempDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsInCompanyAsync(string agentId, string companyId) =>
        _context.AgentPhotographyCompanies.AnyAsync(x => x.AgentId == agentId && x.PhotographyCompanyId == companyId);

    public async Task AddToCompanyAsync(AgentPhotographyCompany link) =>
        await _context.AgentPhotographyCompanies.AddAsync(link);

    public Task SaveChangesAsync() =>
        _context.SaveChangesAsync();

    public IQueryable<Agent> QueryByCompany(string companyId) =>
        _context.AgentPhotographyCompanies
            .Where(x => x.PhotographyCompanyId == companyId)
            .Select(x => x.Agent)
            .Where(a => !a.User.IsDeleted);
}
