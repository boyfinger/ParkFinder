using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class ParkingLotRepository(ParkFinderMasterContext context) : GeneralRepository<ParkingLot>(context), IParkingLotRepository
    {
        public async Task<IEnumerable<ParkingLot>> GetParkingLotDetail(Guid providerId)
        {
            return await context.ParkingLots
        .Include(p => p.Provider)
        .Include(p => p.Reviews)
        .Where(p => p.ProviderId == providerId)
        .ToListAsync();
        }
    }
}
