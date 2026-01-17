using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.CartRequest
{
    public class GetUserCartRequest(int userID, int isWishlist)
    {
        [Required(ErrorMessage = "User ID is required!")]
        public int UserID { get; set; } = userID;
        public int IsWishlist { get; set; } = isWishlist;
    }
}
