using System;

namespace CarMarketplace.Api.Models
{
    public enum UserRole
    {
        User = 0,
        Dealer = 1,
        Admin = 2
    }

    public class User
    {
        public long Id { get; set; }
        public long? CityId { get; set; }           // FK -> cities (nullable if not chosen)
        public UserRole Role { get; set; } = UserRole.User;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? PhoneNumber { get; set; }    // UNIQUE
        public string? Email { get; set; }          // UNIQUE
        public string? GoogleId { get; set; }       // UNIQUE (for google-linked)
        public string? AvatarUrl { get; set; }

        public double? AvgRating { get; set; }
        public int? TotalRating { get; set; }

        public bool IsVerified { get; set; } = false; // we consider user verified if phone OR google email present & matched
        public byte Status { get; set; } = 1;         // e.g. 0 = blocked, 1 = active

        public string? RememberToken { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        // public City? City { get; set; } // if you have a City entity
    }
}
