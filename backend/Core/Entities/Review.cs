using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Review
{
    public Guid ReviewId { get; set; }

    public Guid? CustomerId { get; set; }

    public Guid? ParkingLotId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? Customer { get; set; }

    public virtual ParkingLot? ParkingLot { get; set; }
}
