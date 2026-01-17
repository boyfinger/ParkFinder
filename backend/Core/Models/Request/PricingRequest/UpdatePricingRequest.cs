using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.PricingRequest
{
    public class UpdatePricingRequest
    {
        [Required(ErrorMessage = "Id is required")]
        public int ProductId { get; set; }
        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a non-negative number.")]
        public int Quantity { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Standard Price must be a non-negative number.")]
        public double StandardPrice { get; set; }

        public double? SalePrice { get; set; }
    }
}
