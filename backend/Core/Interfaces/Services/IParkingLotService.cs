using System.Collections.Generic;
using Core.Models.Dtos;
using Core.Entities;
using Core.Models.Request.ParkingLotRequest;

namespace Core.Interfaces.Services
{
    public interface IParkingLotService
    {
        Task AddParkingLostAsync(AddParkingLotRequest req);
        Task<IReadOnlyList<ParkingLotsLocationDto>> GetParkingLotLocation(string? param);
        Task<ParkingLotsDto> GetParkingLotsAsync(string id);
        Task<IEnumerable<ParkingLot>> GetParkingLotDetail(Guid providerId);

    }
}
