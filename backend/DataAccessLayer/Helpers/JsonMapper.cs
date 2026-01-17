using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models.Dtos;

namespace DataAccessLayer.Helpers
{
    public class JsonMapper
    {
        private JsonMapper() { }

        public static string MapDTOToJSON(List<MapDTO> data)
        {
            var geoJson = new
            {
                type = "FeatureCollection",
                features = data.Select(d => new
                {
                    type = "Feature",
                    geometry = new
                    {
                        type = "Point",
                        coordinates = new[] { d.Lng, d.Lat } 
                    },
                    properties = new
                    {
                        id = d.Id,
                        name = d.Name,
                        description = d.Description,
                        pricePerHour = d.PricePerHour,
                        features = d.ParkingLotFeatures
                    }
                })
            };
            return System.Text.Json.JsonSerializer.Serialize(geoJson);
        }
    }
}
