using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.ReviewRequest
{
    public class AddReviewRequest
    {
        [Required(ErrorMessage = "Parking lot ID is required.")]
        public Guid ParkingLotId { get; set; }
        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public Guid CustomerId { get; set; } // This will be set in the controller based on the authenticated user
    }
}
