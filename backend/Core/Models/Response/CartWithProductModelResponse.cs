

using Core.Entities;
using Core.Models.Response.ProductResponse;

namespace Core.Models.Response
{
    public class CartWithProductModelResponse
    {
        public CartWithProductModelResponse(int userId, int cartId, UserProductResponse product, int quantity, int isWishlist)
        {
            UserId = userId;
            CartId = cartId;
            Product = product;
            Quantity = quantity;
            IsWishlist = isWishlist;
        }

        public int UserId { get; set; }
        public int CartId { get; set; }
        public UserProductResponse Product {  get; set; }
        public int Quantity { get; set; }
        public int IsWishlist { get; set; }
    }
}
