using Microsoft.EntityFrameworkCore;
using CarMarketplace.Api.Models;

namespace CarMarketplace.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }

        // ====== DbSets ======
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<OtpCode> OtpCodes { get; set; } = null!;
        public DbSet<SearchAlert> SearchAlerts { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================
            // USERS
            // ============================
            var user = modelBuilder.Entity<User>();

            user.HasKey(u => u.Id);

            user.Property(u => u.Email).HasMaxLength(255);
            user.Property(u => u.PhoneNumber).HasMaxLength(30);
            user.Property(u => u.GoogleId).HasMaxLength(200);

            // Unique fields 
            // (HasFilter(null) = يسمح أن تكون القيمة NULL بدون خرق الـ Unique)
            user.HasIndex(u => u.Email).IsUnique().HasFilter(null);
            user.HasIndex(u => u.PhoneNumber).IsUnique().HasFilter(null);
            user.HasIndex(u => u.GoogleId).IsUnique().HasFilter(null);

            // Convert enum to string
            user.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(50);

            user.Property(u => u.CreatedAt).HasColumnType("datetime");
            user.Property(u => u.UpdatedAt).HasColumnType("datetime");

            // ============================
            // OTP Codes
            // ============================
            var otp = modelBuilder.Entity<OtpCode>();

            otp.HasKey(o => o.Id);
            otp.Property(o => o.Code).HasMaxLength(10).IsRequired();

            otp.Property(o => o.PhoneNumber).HasMaxLength(30);
            otp.Property(o => o.Email).HasMaxLength(255);

            otp.Property(o => o.Purpose).HasConversion<string>().HasMaxLength(50);

            otp.Property(o => o.ExpiresAt).HasColumnType("datetime");

            // OTP → User (optional)
            otp.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ============================
            // SEARCH ALERTS
            // ============================
            var s = modelBuilder.Entity<SearchAlert>();

            s.HasKey(a => a.Id);

            // SearchAlert belongs to User
            s.HasOne<User>()
             .WithMany()
             .HasForeignKey(a => a.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            s.Property(a => a.CreatedAt).HasColumnType("datetime");
            s.Property(a => a.UpdatedAt).HasColumnType("datetime");

            // ملاحظة: باقي الجداول (Vehicle / Images / Features...)
            // رح نضيفها لما يجهز ERD بشكل كامل
        }
    }
}
