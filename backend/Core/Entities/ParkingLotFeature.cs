using System;

namespace Core.Entities;

public partial class ParkingLotFeature
{
    public Guid ParkingLotId { get; set; }
    public int FeatureId { get; set; }

    //public virtual ParkingLot ParkingLot { get; set; } = null!;
    //public virtual Feature Feature { get; set; } = null!;
} 