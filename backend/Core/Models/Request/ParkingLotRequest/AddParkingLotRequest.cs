using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.ParkingLotRequest
{
    public class AddParkingLotRequest
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
        [Required]
        public double Latitude { get; set; }
        [Required]
        public double Longitude { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

        public decimal? PricePerHour { get; set; }

        public string? Utilities { get; set; }
        [Required]
        public int TotalSlots { get; set; }
    }
}
