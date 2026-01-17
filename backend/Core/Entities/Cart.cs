namespace Core.Entities
{
    public class Cart
    {
        public Cart(int userId, int productId, int quantity, int isWishlist)
        {
            UserId = userId;
            ProductId = productId;
            Quantity = quantity;
            IsWishlist = isWishlist;
        }

        public int Id { get; set; }

        public int Quantity { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        public int IsWishlist { get; set; }

        public virtual Product Product { get; set; } = null!;

        public virtual User User { get; set; } = null!;
    }
}