using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.CartRequest
{
    public class CartWithProductModelRequest
    {
        public int UserId { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public double ProductPrice { get; set; }
        public string Image { get; set; }
        public int size { get; set; }
        public int Quantity { get; set; }
        public int IsWishlist { get; set; }
    }
}
