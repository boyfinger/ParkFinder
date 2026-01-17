using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IParkingLotRepository : IGeneralRepository<ParkingLot>
    {
        Task<IEnumerable<ParkingLot>> GetParkingLotDetail(Guid providerId);
    }
}
