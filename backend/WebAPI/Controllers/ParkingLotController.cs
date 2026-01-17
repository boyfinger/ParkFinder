using AutoMapper;
using Core.Interfaces.Services;
using Core.Models.Request.ParkingLotRequest;
using Microsoft.AspNetCore.Authorization;
using DataAccessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models.Presenter.ParkingLot;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingLotController(IParkingLotService parkingLotService, IMapper mapper) : ControllerBase
    {
        [HttpPost("registerParkingLot")]
        public async Task<IActionResult> AddParkingLot(ParkingLotFormPresenter pre)
        {
            var model = mapper.Map<AddParkingLotRequest>(pre);

            var validationContext = new ValidationContext(model);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
            {
                return BadRequest(validationResults);
            }

            await parkingLotService.AddParkingLostAsync(model);
            return Ok(model);
        }
        [HttpGet("detailForProvider")]
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> GetParkingLotDetail()
        {
            var userIdClaim = User.FindFirst("Id")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            Guid providerId = Guid.Parse(userIdClaim);

            var result = await parkingLotService.GetParkingLotDetail(providerId);
            
            if (!result.Any())
                return Forbid();

            var presenters = mapper.Map<List<GetParkingLotDetailForProviderPresenter>>(result);

            return Ok(presenters);
        }

        [AllowAnonymous]
        [HttpGet("detail/{id:guid}")]
        public async Task<IActionResult> GetParkingLotDetail(string? id)
        {
            var res = await parkingLotService.GetParkingLotsAsync(id);
            return Ok(res);
        }

        [AllowAnonymous]
        [HttpGet("search/{param}")]
        public async Task<IActionResult> GetParkingLotLocation(string? param)
        {
            var res = await parkingLotService.GetParkingLotLocation(param);
            return Ok(res);
        }
    }
}
