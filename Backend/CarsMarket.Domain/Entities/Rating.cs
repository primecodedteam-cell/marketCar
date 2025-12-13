using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class Rating
{
    public ulong Id { get; set; }

    public ulong ReviewerId { get; set; }

    public ulong DealerId { get; set; }

    public byte Rate { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User Dealer { get; set; } = null!;

    public virtual User Reviewer { get; set; } = null!;
}
