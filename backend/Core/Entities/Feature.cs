using System;
using System.Collections.Generic;

namespace Core.Entities;

public partial class Feature
{
    public int FeatureId { get; set; }
    public string Name { get; set; } = null!;
    public virtual ICollection<ParkingLotFeature> ParkingLotFeatures { get; set; } = new List<ParkingLotFeature>();
} 