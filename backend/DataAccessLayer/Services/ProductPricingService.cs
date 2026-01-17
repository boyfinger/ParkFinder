using Core.Constants;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Request.PricingRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class ProductPricingService(IUnitOfWork unitOfWork, IProductService productService) : IProductPricingService
    {
        public async Task AddProductPricing(AddPricingRequest req)
        {
            var newestProduct = await productService.GetNewestAddedProduct();
            var standard = new ProductPricing
            {
                Price = req.StandardPrice,
                PricingType = PricingConstants.PricingStandard,
                ProductId = newestProduct!.Id + 1,
            };
            if (req.StartDate != null)
            {
                var sale = new ProductPricing
                {
                    Price = req.SalePrice,
                    EndDate = req.EndDate,
                    PricingType = PricingConstants.PricingSale,
                    ProductId = newestProduct.Id,
                    StartDate = req.StartDate
                };
                 unitOfWork.GetRepository<IProductPricingsRepository>().AddAsync(sale);
                await unitOfWork.SaveAsync();
            }

            unitOfWork.GetRepository<IProductPricingsRepository>().AddAsync(standard);

            await unitOfWork.SaveAsync();
        }

        public async Task UpdateProductPricingAsync(UpdatePricingRequest req)
        {
            var standardPrice =await GetPrice(req.ProductId,PricingConstants.PricingStandard);
            var salePrice = await GetPrice(req.ProductId, PricingConstants.PricingSale);

            if (standardPrice!.Price != req.StandardPrice)
            {
                var newStandard =
                    new ProductPricing(req.StandardPrice, PricingConstants.PricingStandard, req.ProductId);
                unitOfWork.GetRepository<IProductPricingsRepository>().AddAsync(newStandard);
                await unitOfWork.SaveAsync();
            }
            if (req.StartDate != null)
            {
                if (salePrice!.Price != req.SalePrice || salePrice.StartDate != req.StartDate || salePrice.EndDate != req.EndDate)
                {
                    var newSale = new ProductPricing
                    {
                        Price = req.SalePrice,
                        EndDate = req.EndDate,
                        PricingType = PricingConstants.PricingSale,
                        ProductId = req.ProductId,
                        StartDate = req.StartDate
                    };
                    unitOfWork.GetRepository<IProductPricingsRepository>().AddAsync(newSale);
                    await unitOfWork.SaveAsync();
                }
            }


            await unitOfWork.SaveAsync();
        }

        private async Task<ProductPricing?> GetPrice(int productId, string pricingType)
        {
           var queryBuilder = unitOfWork.GetRepository<IProductPricingsRepository>().GetQueryBuilder();
     
           var query = from price in queryBuilder
                        where price.ProductId == productId
                        && price.PricingType == pricingType
                        orderby price.PricingId descending
                        select price;

            return await query.FirstOrDefaultAsync();
           
        }
    }
}

