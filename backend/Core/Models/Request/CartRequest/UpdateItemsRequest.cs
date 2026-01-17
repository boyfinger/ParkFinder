using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.CartRequest
{
    public class UpdateItemsRequest
    {
        public int CartId { get; set; }

        public int Quantity { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        public int IsWishlist { get; set; }
    }
}
