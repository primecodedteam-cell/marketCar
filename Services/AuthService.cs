using CarMarketplace.Api.Data;
using CarMarketplace.Api.Dtos.Auth;
using CarMarketplace.Api.Interfaces;
using CarMarketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;

        public AuthService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<bool> SendOtpAsync(SendOtpDto dto)
        {
            // 1) توليد كود
            var code = new Random().Next(1000, 9999).ToString();

            // 2) حذف الأكواد القديمة
            var oldCodes = _db.OtpCodes.Where(x => x.PhoneNumber == dto.PhoneNumber);
            _db.OtpCodes.RemoveRange(oldCodes);

            // 3) إنشاء سجل جديد
            var otp = new OtpCode
            {
                PhoneNumber = dto.PhoneNumber,
                OtpCodeValue = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2),
                CreatedAt = DateTime.UtcNow
            };

            await _db.OtpCodes.AddAsync(otp);
            await _db.SaveChangesAsync();

            // 4) إرسال الكود (لاحقاً عبر SMS)
            Console.WriteLine("OTP = " + code);

            return true;
        }

        public async Task<string?> VerifyOtpAsync(VerifyOtpDto dto)
        {
            // 1) البحث عن كود
            var otp = await _db.OtpCodes
                .Where(x => x.PhoneNumber == dto.PhoneNumber)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null) return null;

            // 2) التحقق من انتهاء الصلاحية
            if (otp.ExpiresAt < DateTime.UtcNow) return null;

            // 3) التحقق من تطابق الكود
            if (otp.OtpCodeValue != dto.OtpCode) return null;

            // 4) حذف الكود بعد التحقق
            _db.OtpCodes.Remove(otp);
            await _db.SaveChangesAsync();

            // 5) لاحقاً رح نعمل JWT Token
            return "TEMP_TOKEN";
        }
    }
}
