using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class SearchAlert
{
    public ulong Id { get; set; }

    public ulong UserId { get; set; }

    public ulong? CityId { get; set; }

    public ulong? VehicleTypeId { get; set; }

    public ulong? BrandId { get; set; }

    public ulong? ModelId { get; set; }

    public int? PriceMin { get; set; }

    public int? PriceMax { get; set; }

    public int? YearMin { get; set; }

    public int? YearMax { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual City? City { get; set; }

    public virtual Model? Model { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual VehicleType? VehicleType { get; set; }
}
