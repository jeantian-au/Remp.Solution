using Remp.Service.DTOs;

namespace Remp.Service.Interfaces;

public interface IListingCaseService
{
    Task<ListingCaseResponseDto> CreateAsync(string userId, CreateListingCaseRequestDto dto);
    Task<ListingCaseDetailsResponseDto> GetByIdAsync(int id, string userId, string role);
}
