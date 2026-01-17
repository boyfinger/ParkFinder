using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.ReviewRequest
{
    public class UpdateReviewRequest
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
