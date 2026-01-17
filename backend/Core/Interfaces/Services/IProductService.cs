using Core.Entities;
using Core.Models.Request.ProductRequest;
using Core.Models.Response.ProductResponse;

namespace Core.Interfaces.Services
{
    public interface IProductService
    {
        Task<GetProductResponse> GetProduct(GetProductRequest req);
        Task<Product?> GetProductById(int productId);
        Task AddProductAsync(AddProductRequest req);
        Task UpdateProductAsync(AddProductRequest req);
        Task<Product?> GetNewestAddedProduct();
        Task<IEnumerable<Product>> GetSuggestionBySearchInput(String input, int numberOfSuggestions);
    }
}
