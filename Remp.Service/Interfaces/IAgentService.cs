using Remp.Service.DTOs;

namespace Remp.Service.Interfaces;

public interface IAgentService
{
    Task<UserProfileResponseDto> FindByEmailAsync(string email);
}
