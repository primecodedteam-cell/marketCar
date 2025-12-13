using System;
using System.Collections.Generic;

namespace CarsMarket.Domain.Entities;

public partial class OtpCode
{
    public ulong Id { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string OtpCode1 { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? CreatedAt { get; set; }
}
