namespace Core.Models.Dtos
{
    public class ParkingLotsDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public TimeOnly? OpenTime { get; set; }
        public TimeOnly? CloseTime { get; set; }
        public decimal? PricePerHour { get; set; }
        public string? Utilities { get; set; }
        public int? TotalSlots { get; set; }
        public int? AvailableSlots { get; set; }
        public string? Status { get; set; }
        public double Rating { get; set; } 
        public string? ProviderName { get; set; } 
    }
}
