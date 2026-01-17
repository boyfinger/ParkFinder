using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Dtos
{
    public class ReviewDto
    {
        public Guid? ParkingLotId { get; set; }
        public string? ParkingLotName { get; set; }
        public decimal? PricePerHour { get; set; }   
        public double? AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }
}
