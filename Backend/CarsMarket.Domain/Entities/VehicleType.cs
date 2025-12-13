using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class VehicleType
{
    public ulong Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Feature> Features { get; set; } = new List<Feature>();

    public virtual ICollection<Model> Models { get; set; } = new List<Model>();

    public virtual ICollection<SearchAlert> SearchAlerts { get; set; } = new List<SearchAlert>();

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
