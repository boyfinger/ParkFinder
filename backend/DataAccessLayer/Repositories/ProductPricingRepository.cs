using Core.Entities;
using Core.Interfaces.Repositories;

namespace DataAccessLayer.Repositories
{
    public class ProductPricingRepository(ParkFinderMasterContext context)
        : GeneralRepository<ProductPricing>(context), IProductPricingsRepository;
}
