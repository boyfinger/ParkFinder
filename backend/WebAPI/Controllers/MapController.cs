using Core.Interfaces.Services;
using DataAccessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapController(IMapService mapService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetMap()
        {
            var mapDataJSON = mapService.GetMapData();
            return Content(mapDataJSON, "application/json");
        }
    }
}
