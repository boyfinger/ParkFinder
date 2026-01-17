using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Booking
{
    public Guid BookingId { get; set; }

    public Guid? CustomerId { get; set; }

    public Guid? ParkingLotId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? Customer { get; set; }

    public virtual ParkingLot? ParkingLot { get; set; }
}
