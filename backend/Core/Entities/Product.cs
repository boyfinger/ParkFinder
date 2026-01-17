namespace Core.Entities
{
    public partial class Product
    {
        public Product() { }
        public Product(int id, string name, int status, string? description, int quantity, int numOfOrders, double rating, int cateId, int sizeId, string? image)
        {
            Id = id;
            Name = name;
            Status = status;
            Description = description;
            Quantity = quantity;
            NumOfOrders = numOfOrders;
            Rating = rating;
            CateId = cateId;
            SizeId = sizeId;
            Image = image;
        }

        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int Status { get; set; }

        public string? Description { get; set; }

        public int Quantity { get; set; }
        public int NumOfOrders { get; set; }
        public double Rating { get; set; }

        public int CateId { get; set; }

        public int SizeId { get; set; }

        public string? Image { get; set; }

        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

        public virtual ICollection<ProductPricing> ProductPricings { get; set; } = new List<ProductPricing>();

        public virtual Category Cate { get; set; } = null!;

        public virtual Size Size { get; set; } = null!;

    }
}