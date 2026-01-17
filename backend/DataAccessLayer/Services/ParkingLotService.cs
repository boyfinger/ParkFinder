using Core.Constants;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Dtos;
using Core.Models.Request.ParkingLotRequest;
using DataAccessLayer.Repositories;
using DataAccessLayer.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class ParkingLotService(IUnitOfWork uow) : IParkingLotService
    {
        public async Task AddParkingLostAsync(AddParkingLotRequest req)
        {
            var parkingLot = new ParkingLot
            {
                ParkingLotId = Guid.NewGuid(),
                ProviderId = Guid.NewGuid(), // This should be set to the actual provider's ID
                Name = req.Name,
                Description = req.Description,
                Latitude = req.Latitude,
                Longitude = req.Longitude,
                OpenTime = req.OpenTime,
                CloseTime = req.CloseTime,
                PricePerHour = req.PricePerHour,
                Utilities = req.Utilities,
                TotalSlots = req.TotalSlots,
                AvailableSlots = req.TotalSlots, // Initially, all slots are available
                //Status = ParkingLotConstants.Pending, // Assuming the initial status is pending
                CreatedAt = DateTime.UtcNow
            };

            uow.GetRepository<IParkingLotRepository>().AddAsync(parkingLot);
            await uow.SaveAsync();
        }
        public async Task<IEnumerable<ParkingLot>> GetParkingLotDetail( Guid providerId)
        {
            return await uow.GetRepository<IParkingLotRepository>().GetParkingLotDetail(providerId);
        }

        public async Task<IReadOnlyList<ParkingLotsLocationDto>> GetParkingLotLocation(string? param)
        {
            if (string.IsNullOrWhiteSpace(param))
            {
                return null;
            }

            var query = uow.GetRepository<IParkingLotRepository>()
                .GetQueryBuilder();

            IReadOnlyList<ParkingLotsLocationDto> dto = await query
                .Where(p => EF.Functions.Like(p.Name, $"%{param}%"))
                .Select(
                    p => new ParkingLotsLocationDto
                    {
                        Name = p.Name,
                        Latitude = p.Latitude,
                        Longitude = p.Longitude,
                    }
                ).ToListAsync();

            return dto;
        }

        public async Task<ParkingLotsDto?> GetParkingLotsAsync(string id)
        {
            if (id == null) { throw new ArgumentNullException(nameof(id)); }

            var query = uow.GetRepository<IParkingLotRepository>()
                .GetQueryBuilder();

            var dto = await query
                .Where(p => p.ParkingLotId.ToString() == id)
                .Select(p => new ParkingLotsDto
                {
                    Id = p.ParkingLotId,
                    Name = p.Name,
                    Description = p.Description,
                    OpenTime = p.OpenTime,
                    CloseTime = p.CloseTime,
                    PricePerHour = p.PricePerHour,
                    Utilities = p.Utilities,
                    TotalSlots = p.TotalSlots,
                    AvailableSlots = p.AvailableSlots,
                    Status = p.Status,

                    Rating = p.Reviews.Any() ? p.Reviews.Average(r => (double)(r.Rating ?? 0)) : 0,
                    ProviderName = p.Provider != null ? p.Provider.FullName : null
                })
                .FirstOrDefaultAsync();

            return dto;
        }

    }
}
