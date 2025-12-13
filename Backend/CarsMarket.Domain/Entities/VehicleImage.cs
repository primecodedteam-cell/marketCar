using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class VehicleImage
{
    public ulong Id { get; set; }

    public ulong VehicleId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public bool? IsCover { get; set; }

    public int? OrderIndex { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
