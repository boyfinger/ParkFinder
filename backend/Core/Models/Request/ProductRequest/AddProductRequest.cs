using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.ProductRequest
{
    public class AddProductRequest
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a non-negative number.")]
        public int Quantity { get; set; }
        public int NumOfOrders { get; set; }
        public double Rating { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Standard Price must be a non-negative number.")]
        public double StandardPrice { get; set; }

        public double? SalePrice { get; set; }

        public string? Image { get; set; }

        [Required] public int CateId { get; set; }

        [Required] public int SizeId { get; set; }

        [Required] public int Status { get; set; } = 1;
    }
}
