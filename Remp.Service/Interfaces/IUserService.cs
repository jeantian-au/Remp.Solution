using Remp.Service.DTOs;

namespace Remp.Service.Interfaces;

public interface IUserService
{
    Task<UserProfileResponseDto> GetCurrentUserAsync(string userId);
}
