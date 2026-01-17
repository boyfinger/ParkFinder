using Core.Entities;

namespace Core.Models.Response
{
    public class AddToCartResponse
    {
        public AddToCartResponse(int userId,Product addedProduct, int quantity, int isWishlist)
        {
            UserId = userId;
            AddedProduct = addedProduct;
            Quantity = quantity;
            IsWishlist = isWishlist;
        }

        public int UserId { get; set; }
        public Product AddedProduct { get; set; }
        public int Quantity { get; set; }
        public int IsWishlist { get; set; }
    }
}