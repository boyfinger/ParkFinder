using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces.Services
{
    public interface ITileService
    {
        Task<Tile> GetTile(int zoom, int x, int y);
    }
}
