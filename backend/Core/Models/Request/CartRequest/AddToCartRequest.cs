using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.CartRequest
{
    public class AddToCartRequest
    {
        [Required(ErrorMessage = "User Id is required!")]
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int IsWishlist { get; set; }
    }
}
