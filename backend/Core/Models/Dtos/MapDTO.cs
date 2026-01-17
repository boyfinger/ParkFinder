using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Dtos
{
    public class MapDTO
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? PricePerHour { get; set; }
        public virtual ICollection<ParkingLotFeature> ParkingLotFeatures { get; set; } = new List<ParkingLotFeature>();
        public double? Lat { get; set; }
        public double? Lng { get; set; }
    }
}
