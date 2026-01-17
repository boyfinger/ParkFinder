using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Dtos;
using DataAccessLayer.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class MapService(IUnitOfWork uow) : IMapService
    {
        public string GetMapData()
        {
            var query = uow.GetRepository<IParkingLotRepository>()
                .GetQueryBuilder().Include("ParkingLotFeatures");

            var mapData = query.Select(
                    data => new MapDTO
                    {
                        Id = data.ParkingLotId,
                        Name = data.Name,
                        Description = data.Description,
                        ParkingLotFeatures = data.ParkingLotFeatures,
                        Lat = data.Latitude,
                        Lng = data.Longitude
                    }
                ).ToList();
            return JsonMapper.MapDTOToJSON(mapData);
        }
    }
}
