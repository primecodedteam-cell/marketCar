using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class Feature
{
    public ulong Id { get; set; }

    public ulong VehicleTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Unit { get; set; }

    public string DataType { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<VehicleFeature> VehicleFeatures { get; set; } = new List<VehicleFeature>();

    public virtual VehicleType VehicleType { get; set; } = null!;
}
