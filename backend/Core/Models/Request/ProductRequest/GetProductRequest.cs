using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.ProductRequest
{
    public class GetProductRequest
    {
        public int? UserId { get; set; }
        public int? PageSize { get; set; }
        public int? PageIndex { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public int? Status { get; set; }
    }
}
