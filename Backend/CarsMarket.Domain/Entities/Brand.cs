using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class Brand
{
    public ulong Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Model> Models { get; set; } = new List<Model>();

    public virtual ICollection<SearchAlert> SearchAlerts { get; set; } = new List<SearchAlert>();

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
