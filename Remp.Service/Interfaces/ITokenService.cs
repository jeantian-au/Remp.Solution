using Remp.Models.Entities;

namespace Remp.Service.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user, IList<string> roles);
}
