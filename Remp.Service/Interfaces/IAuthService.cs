using Remp.Service.DTOs;
namespace Remp.Service.Interfaces;

public interface IAuthService
{
    Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    Task ChangePasswordAsync(string userId, ChangePasswordRequestDto dto);
    Task<RegisterResponseDto> RegisterByCompanyAsync(string companyId, CreateAgentRequestDto dto);
}
