using Core.Entities;

namespace Core.Models.Response.ProductResponse
{
    public class GetProductResponse(PaginatedList<Product> products, int totalCount)
    {
        public IEnumerable<Product> Products { get; set; } = products;
        public int TotalCount { get; set; } = totalCount;
    }
}
