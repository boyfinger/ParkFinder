using Core.Entities;

namespace Core.Models.Response.SearchSuggestionResponse
{
    public class SearchSuggestionResponse(IEnumerable<Category?> categories, IEnumerable<Product?> products)
    {
        public IEnumerable<Category?> Categories { get; set; } = categories;
        public IEnumerable<Product?> Products { get; set; } = products;
    }
}
