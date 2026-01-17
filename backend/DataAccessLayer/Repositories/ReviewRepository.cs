using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class ReviewRepository(ParkFinderMasterContext context) : GeneralRepository<Review>(context), IReviewRepository
    {

        public async Task<List<ReviewDto>> GetRatingsByParkingLotAsync(int i)
        {
            var result = await context.Reviews
                .Where(r => r.Rating != null && r.ParkingLotId != null)
                .GroupBy(r => new
                {
                    r.ParkingLotId,
                    r.ParkingLot!.Name,
                    r.ParkingLot.PricePerHour
                })
                .Select(g => new ReviewDto
                {
                    ParkingLotId = g.Key.ParkingLotId,
                    ParkingLotName = g.Key.Name,
                    PricePerHour = g.Key.PricePerHour.HasValue
                        ? g.Key.PricePerHour
                        : null,
                    AverageRating = g.Average(r => r.Rating),
                    TotalReviews = g.Count()
                })
                .OrderByDescending(r => r.AverageRating)
                .ThenByDescending(r => r.TotalReviews)
                .Take(i)
                .ToListAsync();

            return result;
        }

        public async Task<Review?> GetReviewById(Guid reviewId)
        {
            return await context.Reviews
                .Include(r => r.ParkingLot)
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }

        public async Task<List<Review>> GetReviewsByUserAndParkingLot(Guid userId, Guid parkingLotId, int page, int pageSize)
        {
            var reviewsQuery = context.Reviews
                .Where(r => r.CustomerId == userId && r.ParkingLotId == parkingLotId)
                .Include(r => r.ParkingLot)
                .AsQueryable();

            if (page > 0 && pageSize > 0)
            {
                reviewsQuery = reviewsQuery
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize);
            }

            return await reviewsQuery.ToListAsync();
        }
    }
}
