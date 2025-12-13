using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class User
{
    public ulong Id { get; set; }

    public ulong? CityId { get; set; }

    public string Role { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? Email { get; set; }

    public string? GoogleId { get; set; }

    public string Gender { get; set; } = null!;

    public string? AvatarUrl { get; set; }

    public decimal? AvgRating { get; set; }

    public int? TotalRating { get; set; }

    public bool? IsVerified { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? LastLoginAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual City? City { get; set; }

    public virtual ICollection<Rating> RatingDealers { get; set; } = new List<Rating>();

    public virtual ICollection<Rating> RatingReviewers { get; set; } = new List<Rating>();

    public virtual ICollection<SearchAlert> SearchAlerts { get; set; } = new List<SearchAlert>();

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
