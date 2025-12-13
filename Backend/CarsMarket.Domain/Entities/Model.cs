using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class Model
{
    public ulong Id { get; set; }

    public ulong VehicleTypeId { get; set; }

    public ulong BrandId { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<SearchAlert> SearchAlerts { get; set; } = new List<SearchAlert>();

    public virtual VehicleType VehicleType { get; set; } = null!;

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
