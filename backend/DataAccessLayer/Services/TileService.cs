using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;
using Core.Helpers;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Singleton)]

    public class TileService(IWebHostEnvironment env) : ITileService
    {
        /// <summary>
        /// Flip the Y axis because the tile need so
        /// </summary>
        private int FLipY(int zoom, int y)
        {
            return (1 << zoom) - 1 - y;
        }

        public Task<Tile> GetTile(int zoom, int x, int y)
        {
            if (zoom < 0 || x < 0 || y < 0)
            {
                throw new ArgumentOutOfRangeException("Invalid coordinates");
            }

            //TODO: Implement a dynamic tile set path later, hard set for testing only
            string tileSetPath = Path.Combine(env.WebRootPath, "data", "giga_legit_data.mbtiles");


            if (!TileHelpers.IsFileLegit(tileSetPath))
            {
                throw new ArgumentException("Where file?");
            }

            return TileHelpers.GetTile(zoom, x, FLipY(zoom, y), tileSetPath);
        }
    }
}
