using Core.Models.Request.CartRequest;
using Core.Models.Response;

namespace Core.Interfaces.Services
{
    public interface ICartService
    {
        Task<IEnumerable<CartWithProductModelResponse>> GetUserCart(GetUserCartRequest req);
        Task AddToCart(AddToCartRequest req);
        Task RemoveFromCart(RemoveCartItemRequest req);

        Task UpdateItems(UpdateItemsRequest req);


    }
}
