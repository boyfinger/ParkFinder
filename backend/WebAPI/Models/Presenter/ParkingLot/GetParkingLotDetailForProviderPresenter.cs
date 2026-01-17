namespace Presentation.Models.Presenter.ParkingLot
{
    public class GetParkingLotDetailForProviderPresenter
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

        public decimal? PricePerHour { get; set; }

        public string? Utilities { get; set; }

        public int TotalSlots { get; set; }
    }
}
