using Core.Interfaces.Services;
using Core.Models.Request.SearchSuggestionRequest;
using Core.Models.Response.SearchSuggestionResponse;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class SearchSuggestionService(IProductService productService, ICategoryService categoryService) : ISearchSuggestionService
    {
        public async Task<SearchSuggestionResponse> SuggestAsync(SearchSuggestionRequest request)
        {
            var categoriesSuggested = await categoryService.GetSuggestionBySearchInput(request.Input!);
            var productSuggested = await productService.GetSuggestionBySearchInput(request.Input!,request.NumberOfProductSuggestion);
            //elastic search, cache
                var response = new SearchSuggestionResponse(categoriesSuggested, productSuggested);
            return response;
        }
    }
}
