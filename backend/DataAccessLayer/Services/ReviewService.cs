using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Dtos;
using Core.Models.Request.ReviewRequest;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class ReviewService(IUnitOfWork uow) : IReviewService
    {
        public async Task<List<ReviewDto>> GetRatingsByParkingLotAsync(int i)
        {
            return await uow.GetRepository<IReviewRepository>().GetRatingsByParkingLotAsync(i);
        }

        public async Task AddReviewAsync(AddReviewRequest request)
        {
            var review = new Review
            {
                ReviewId = Guid.NewGuid(),
                ParkingLotId = request.ParkingLotId,
                Rating = request.Rating,
                Comment = request.Comment,
                CustomerId = request.CustomerId,
                CreatedAt = DateTime.Now
            };
            uow.GetRepository<IReviewRepository>().AddAsync(review);
            await uow.SaveAsync();
        }

        public async Task<List<Review>> GetReviewsByUserAndParkingLot(Guid userId, Guid parkingLotId, int page, int pageSize)
        {
            return await uow.GetRepository<IReviewRepository>()
                .GetReviewsByUserAndParkingLot(userId, parkingLotId, page, pageSize);
        }

        public async Task DeleteReview(Guid reviewId)
        {
            var reviewRepository = uow.GetRepository<IReviewRepository>();
            var review = await reviewRepository.GetReviewById(reviewId);
            if (review != null)
            {
                reviewRepository.DeleteAsync(review);
                await uow.SaveAsync();
            }
        }

        public async Task<Review?> GetReviewByIdAsync(Guid id)
        {
            return await uow.GetRepository<IReviewRepository>().GetReviewById(id);
        }

        public async Task<Review?> UpdateReview(UpdateReviewRequest request)
        {
            var review = await uow.GetRepository<IReviewRepository>().GetReviewById(request.Id);
            if (review != null)
            {
                review.Rating = request.Rating;
                review.Comment = request.Comment;
                uow.GetRepository<IReviewRepository>().UpdateAsync(review);
                await uow.SaveAsync();
                return review;
            }
            else
            {
                throw new KeyNotFoundException("Review not found.");
            }
        }
    }
}
