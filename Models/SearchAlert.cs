using System;

namespace CarMarketplace.Api.Models
{
    public class SearchAlert
    {
        public long Id { get; set; }
        public long UserId { get; set; }         // FK -> users
        public long? VehicleTypeId { get; set; } // FK -> vehicle_types (nullable)
        public long? CityId { get; set; }
        public long? BrandId { get; set; }
        public long? ModelId { get; set; }

        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
