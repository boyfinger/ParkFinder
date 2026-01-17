using AutoMapper;
using Core.Interfaces.Services;
using Core.Models.Request.PricingRequest;
using Microsoft.AspNetCore.Mvc;
using Presentation.Configurations.Authorization.AuthorizationAttributes;
using Presentation.Models.Presenter.Product;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ProductPricingController(IProductPricingService pricingService, IMapper mapper) : ControllerBase
    {
        [RoleAuthorization("admin")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateProductPricing(ProductFormPresenter pre) 
        {
            var model = mapper.Map<UpdatePricingRequest>(pre);
            await pricingService.UpdateProductPricingAsync(model);
            return Ok(pre);
        }
        [RoleAuthorization("admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddProductPricing(ProductFormPresenter pre)
        {
            var model = mapper.Map<AddPricingRequest>(pre);
            await pricingService.AddProductPricing(model);
            return Ok(pre);
        }
    }
}
