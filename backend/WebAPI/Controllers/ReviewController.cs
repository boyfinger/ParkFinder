using Core.Interfaces.Services;
using Core.Models.Request.ReviewRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Presentation.Helpers;
using Presentation.Models.Presenter.Review;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController(IReviewService reviewService, IParkingLotService parkingLotService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("RatingsByParkingLot/")]
        public async Task<IActionResult> GetRatingsByParkingLot(int i)
        {
            var ratings = await reviewService.GetRatingsByParkingLotAsync(i);
            return Ok(ratings);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> RateParkingLot(AddReviewPresenter presenter)
        {
            var model = new AddReviewRequest
            {
                ParkingLotId = presenter.ParkingLotId,
                Rating = presenter.Rating,
                Comment = JsonConvert.SerializeObject(presenter.ReviewComment),
            };

            var validationContext = new ValidationContext(model);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
            {
                return BadRequest(validationResults);
            }

            Guid customerId = Guid.Parse(User.FindFirst("Id")?.Value ?? string.Empty);
            model.CustomerId = customerId;

            try
            {
                await reviewService.AddReviewAsync(model);
            }
            catch
            {
                Console.WriteLine($"Error adding review for parking lot {model.ParkingLotId} by user {customerId}.");
                return StatusCode(500, "An error occurred while processing your request.");
            }

            return Ok(model);
        }

        [Authorize]
        [HttpGet("getReviewsByParkingLotId/{parkingLotId}")]
        public async Task<IActionResult> GetReviewsByUserAndParkingLot([FromRoute] Guid parkingLotId, [FromQuery] ReviewQuery query)
        {
            try
            {
                Guid userId = Guid.Parse(User.FindFirst("Id")?.Value ?? string.Empty);
                var reviews = await reviewService.GetReviewsByUserAndParkingLot(userId, parkingLotId, query.Page, query.PageSize);
                var parkingLot = await parkingLotService.GetParkingLotsAsync(parkingLotId.ToString());
                if (parkingLot == null)
                {
                    return NotFound("Parking lot not found.");
                }
                var presenter = new
                {
                    ParkingLotName = parkingLot.Name,
                    Reviews = reviews.Select(r =>
                    {
                        var comment = JsonConvert.DeserializeObject<ReviewComment>(r.Comment);
                        return new
                        {
                            Id = r.ReviewId,
                            r.Rating,
                            r.CreatedAt,
                            Comment = string.Join(", ", comment.LikedFeatures.Concat(comment.FeaturesToBeImproved)),
                            comment.AdditionalComments,
                        };
                    }).ToList(),
                    TotalReviews = reviews.Count,
                };

                return Ok(presenter);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving reviews: {ex}");
                return StatusCode(500, "Đã có lỗi xảy ra.");
            }
        }

        [Authorize]
        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview([FromRoute] Guid reviewId)
        {
            try
            {
                var review = await reviewService.GetReviewByIdAsync(reviewId);
                if (review == null)
                {
                    return NotFound("Review not found.");
                }
                if (review.CustomerId != Guid.Parse(User.FindFirst("Id")?.Value ?? string.Empty))
                {
                    return Forbid();
                }
                await reviewService.DeleteReview(reviewId);
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting review: {ex}");
                return StatusCode(500, "An error occurred while deleting the review.");
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReviewById(Guid id)
        {
            try
            {
                var review = await reviewService.GetReviewByIdAsync(id);
                if (review == null)
                {
                    return NotFound();
                }
                if (review.CustomerId != Guid.Parse(User.FindFirst("Id")?.Value ?? string.Empty))
                {
                    return Forbid();
                }

                var comment = JsonConvert.DeserializeObject<ReviewComment>(review.Comment);
                var presenter = new
                {
                    review.ReviewId,
                    review.Rating,
                    comment
                };
                return Ok(presenter);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving review: {ex}");
                return StatusCode(500, "An error occurred while retrieving the review.");
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview([FromRoute] Guid id, [FromBody] EditReviewPresenter presenter)
        {
            try
            {
                var comment = JsonConvert.SerializeObject(presenter.Comment);
                var model = new UpdateReviewRequest
                {
                    Id = id,
                    Rating = presenter.Rating,
                    Comment = comment,
                };

                var validationContext = new ValidationContext(model);
                var validationResults = new List<ValidationResult>();

                if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
                {
                    return BadRequest(validationResults);
                }

                var existingReview = await reviewService.GetReviewByIdAsync(id);
                if (existingReview == null)
                {
                    return NotFound("Review not found.");
                }
                if (existingReview.CustomerId != Guid.Parse(User.FindFirst("Id")?.Value ?? string.Empty))
                {
                    return Forbid();
                }

                var review = await reviewService.UpdateReview(model);
                return Ok(new
                {
                    id,
                    model.Rating,
                    comment,
                    review.ParkingLotId
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating review: {ex}");
                return StatusCode(500, "An error occurred while updating the review.");
            }
        }
    }
}
