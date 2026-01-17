using Core.Entities;
using Core.Models.Dtos;

namespace Core.Interfaces.Repositories
{
    public interface IReviewRepository : IGeneralRepository<Review>
    {
        Task<List<ReviewDto>> GetRatingsByParkingLotAsync(int i);
        Task<List<Review>> GetReviewsByUserAndParkingLot(Guid userId, Guid parkingLotId, int page, int pageSize);
        Task<Review?> GetReviewById(Guid reviewId);
    }
}
