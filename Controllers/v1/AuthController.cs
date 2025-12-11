using Microsoft.AspNetCore.Mvc;
using CarMarketplace.Api.Dtos.Auth;
using CarMarketplace.Api.Interfaces;

namespace CarMarketplace.Api.Controllers.v1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // ----------------------------
        // 1) إرسال كود OTP
        // ----------------------------
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpDto dto)
        {
            var success = await _authService.SendOtpAsync(dto);

            if (!success)
                return BadRequest(new { message = "Failed to send OTP" });

            return Ok(new { message = "OTP sent successfully" });
        }

        // ----------------------------
        // 2) التحقق من OTP + إنشاء المستخدم + JWT
        // ----------------------------
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAsync(dto);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new
            {
                token = result.Token,
                user = result.User
            });
        }
    }
}
