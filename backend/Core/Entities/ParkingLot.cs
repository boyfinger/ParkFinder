using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class ParkingLot
{
    public Guid ParkingLotId { get; set; }

    public Guid? ProviderId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public TimeOnly? OpenTime { get; set; }

    public TimeOnly? CloseTime { get; set; }

    public decimal? PricePerHour { get; set; }

    public string? Utilities { get; set; }

    public int? TotalSlots { get; set; }

    public int? AvailableSlots { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual User? Provider { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<ParkingLotFeature> ParkingLotFeatures { get; set; } = new List<ParkingLotFeature>();
}
