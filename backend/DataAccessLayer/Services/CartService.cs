using Core.Entities;
using Core.Helpers;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Request.CartRequest;
using Core.Models.Response;
using Core.Models.Response.ProductResponse;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class CartService(IUnitOfWork uow, PricingHelpers helpers) : ICartService
    {
        public async Task AddToCart(AddToCartRequest req)
        {
            var existingCartItem = await uow.GetRepository<ICartRepository>().FirstOrDefaultAsync(filter:
             c => c.UserId == req.UserId
             && c.ProductId == req.ProductId
             && c.IsWishlist == req.IsWishlist);


            if (existingCartItem != null)
            {
                existingCartItem.Quantity += req.Quantity;
                uow.GetRepository<ICartRepository>().UpdateAsync(existingCartItem);
            }
            else
            {
                
                var newCartItem = new Cart(req.UserId, req.ProductId, req.Quantity, req.IsWishlist);
                uow.GetRepository<ICartRepository>().AddAsync(newCartItem);
            }
            await uow.SaveAsync();
        }
        
        public async Task UpdateItems(UpdateItemsRequest req)
        {
            var items = await uow.GetRepository<ICartRepository>().FirstOrDefaultAsync(filter: p => p.Id == req.CartId);
            if (items != null)
            {
                items.IsWishlist = req.IsWishlist;
                uow.GetRepository<ICartRepository>().UpdateAsync(items);
                await uow.SaveAsync();
            }

        }

        public async Task<IEnumerable<CartWithProductModelResponse>> GetUserCart(GetUserCartRequest req)
        {

            var queryBuilder = uow.GetRepository<ICartRepository>().GetQueryBuilder();
            var result = await queryBuilder
                .Where(x => x.UserId == req.UserID && x.IsWishlist == req.IsWishlist)
                .Include(x => x.Product)
                .Select(x => new CartWithProductModelResponse(x.UserId, x.Id,
                new UserProductResponse(x.Product.Id, x.Product.Name, x.Product.Status,
                                                                        x.Product.Description, x.Quantity, helpers.GetCurrentPrice(x.Product.ProductPricings).Price,
                                                                        x.Product.CateId, x.Product.SizeId, x.Product.Image, x.Product.Cate,x.Product.Size),
                                                                        x.Quantity, x.IsWishlist)).ToListAsync();
            return result;

        }

        public async Task RemoveFromCart(RemoveCartItemRequest req)
        {
            if (req.CartId != null)
            {
                var item = await uow.GetRepository<ICartRepository>().FirstOrDefaultAsync(
                filter:
                p => p.Id == req.CartId);
                uow.GetRepository<ICartRepository>().DeleteAsync(item!);
            }
            else
            {
                var item = await uow.GetRepository<ICartRepository>().FirstOrDefaultAsync(
                filter:
                p => p.ProductId == req.ProductId && p.UserId == req.UserId);
                uow.GetRepository<ICartRepository>().DeleteAsync(item!);
            }
            await uow.SaveAsync();

        }
    }
}