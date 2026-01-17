using Core.Constants;
using Core.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Helpers
{
    [Service(ServiceLifetime.Singleton)]
    public class PricingHelpers
    {

        public ProductPricing GetCurrentPrice(IEnumerable<ProductPricing?> prices)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var activePrices = prices
                .Where(pp => pp != null && pp.StartDate <= currentDate && (pp.EndDate == null || pp.EndDate >= currentDate))
                .OrderByDescending(pp => pp!.PricingType == PricingConstants.PricingSale)
                .ThenByDescending(pp => pp!.PricingId);
            return activePrices.FirstOrDefault()
                   ?? prices.FirstOrDefault(pp => pp?.PricingType == PricingConstants.PricingStandard)!;

        }
    }
}
