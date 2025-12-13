using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class UserSubscription
{
    public ulong Id { get; set; }

    public ulong UserId { get; set; }

    public ulong SubscriptionPlanId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int? RemainingPosts { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual SubscriptionPlan SubscriptionPlan { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
