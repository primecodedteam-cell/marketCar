using CarMarketplace.Api.Models;

namespace CarMarketplace.Api.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
