using Remp.Common.Pagination;
using Remp.Service.DTOs;
namespace Remp.Service.Interfaces;

public interface IUserService
{
    Task<UserProfileResponseDto> GetCurrentUserAsync(string userId);
    Task<PagedResult<UserProfileResponseDto>> GetUsersAsync(PaginationQuery query);
}
