
using Core.Entities;
using Core.Models.Request.PricingRequest;
namespace Core.Interfaces.Services
{
    public interface IProductPricingService
    {
        Task AddProductPricing(AddPricingRequest req);
        Task UpdateProductPricingAsync(UpdatePricingRequest req);
    }
}
