using CarMarketplace.Api.Dtos.Auth;

namespace CarMarketplace.Api.Interfaces
{
    public interface IAuthService
    {
        Task<bool> SendOtpAsync(SendOtpDto dto);
        Task<string?> VerifyOtpAsync(VerifyOtpDto dto);
    }
}
