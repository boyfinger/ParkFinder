namespace Presentation.Models.Presenter.Review
{
    public class AddReviewPresenter
    {
        public Guid ParkingLotId { get; set; }
        public int Rating { get; set; }
        public ReviewComment ReviewComment { get; set; }
    }
}
