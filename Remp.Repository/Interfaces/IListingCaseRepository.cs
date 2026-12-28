using Remp.Models.Entities;

namespace Remp.Repository.Interfaces;

public interface IListingCaseRepository
{
    Task<ListingCase?> GetByIdAsync(int id);
    IQueryable<ListingCase> Query();
    Task AddAsync(ListingCase listingCase);
    Task SaveChangesAsync();
    Task<ListingCase?> GetDetailsByIdAsync(int id);
}
