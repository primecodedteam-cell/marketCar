using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class Vehicle
{
    public ulong Id { get; set; }

    public ulong CityId { get; set; }

    public ulong UserId { get; set; }

    public ulong BrandId { get; set; }

    public ulong VehicleTypeId { get; set; }

    public ulong ModelId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public ushort Year { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = null!;

    public bool? IsFeatured { get; set; }

    public uint? ViewsCount { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual City City { get; set; } = null!;

    public virtual Model Model { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<VehicleFeature> VehicleFeatures { get; set; } = new List<VehicleFeature>();

    public virtual ICollection<VehicleImage> VehicleImages { get; set; } = new List<VehicleImage>();

    public virtual VehicleType VehicleType { get; set; } = null!;
}
