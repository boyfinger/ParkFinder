using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.CartRequest
{
    public class RemoveCartItemRequest
    {
        public int? CartId { get; set; }

        public int? ProductId { get; set; }

        [Required(ErrorMessage ="User Id is required!")]
        public int? UserId { get; set; }
    }
}
