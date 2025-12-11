using CarMarketplace.Api.Models;

namespace CarMarketplace.Api.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
