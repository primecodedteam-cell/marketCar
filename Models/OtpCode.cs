using System;

namespace CarMarketplace.Api.Models
{
    public enum OtpPurpose
    {
        Login = 0,
        LinkGoogle = 1,
        ResetPassword = 2
    }

    public class OtpCode
    {
        public long Id { get; set; }

        // we allow OTP for phone OR email (or both) — keep whichever provided
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        // if we created the user first, will link
        public long? UserId { get; set; }
        public User? User { get; set; }

        public string Code { get; set; } = null!;
        public OtpPurpose Purpose { get; set; } = OtpPurpose.Login;

        public DateTime ExpiresAt { get; set; }
        public bool Used { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
