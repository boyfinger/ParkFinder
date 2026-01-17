using Core.Entities;
using Core.Models.Dtos;
using Core.Models.Request.ReviewRequest;

namespace Core.Interfaces.Services
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetRatingsByParkingLotAsync(int i);
        Task AddReviewAsync(AddReviewRequest request);
        Task<List<Review>> GetReviewsByUserAndParkingLot(Guid userId, Guid parkingLotId, int page, int pageSize);
        Task DeleteReview(Guid reviewId);
        Task<Review?> GetReviewByIdAsync(Guid id);
        Task<Review?> UpdateReview(UpdateReviewRequest request);
    }
}
