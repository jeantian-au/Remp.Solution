using Microsoft.EntityFrameworkCore;
using Remp.DataAccess.Data;
using Remp.Models.Entities;
using Remp.Repository.Interfaces;

namespace Remp.Repository.Repositories;

public class ListingCaseRepository : IListingCaseRepository
{
    private readonly RempDbContext _context;
    public ListingCaseRepository(RempDbContext context)
    {
        _context = context;
    }
    public Task<ListingCase?> GetByIdAsync(int id) =>
        _context.ListingCases.FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted);

    public IQueryable<ListingCase> Query() =>
        _context.ListingCases.Where(l => !l.IsDeleted);

    public async Task AddAsync(ListingCase listingCase) =>
        await _context.ListingCases.AddAsync(listingCase);

    public Task SaveChangesAsync() =>
        _context.SaveChangesAsync();

    public Task<ListingCase?> GetDetailsByIdAsync(int id) =>
        _context.ListingCases
            .Include(l => l.MediaAssets.Where(m => !m.IsDeleted))
            .Include(l => l.AgentListingCases).ThenInclude(a => a.Agent)
            .Include(l => l.CaseContacts)
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted);

}
