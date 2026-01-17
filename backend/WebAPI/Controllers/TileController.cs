using Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class TileController(ITileService tileService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("{z:int}/{x:int}/{y:int}.pbf")]
        public async Task<IActionResult> GetTile(int z, int x, int y)
        {
            var tile = await tileService.GetTile(z, x, y);

            Response.Headers["Content-Encoding"] = "gzip";
            if (tile?.Data == null || tile.Data.Length == 0)
            {
                return File(new byte[0], "application/x-protobuf");  // Or PBF but protobuf sound cooler
            }
            return File(tile.Data, "application/x-protobuf");
        }
    }
}
