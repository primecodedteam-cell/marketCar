using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class VehicleFeature
{
    public ulong Id { get; set; }

    public ulong VehicleId { get; set; }

    public ulong FeatureId { get; set; }

    public string? Value { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Feature Feature { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
