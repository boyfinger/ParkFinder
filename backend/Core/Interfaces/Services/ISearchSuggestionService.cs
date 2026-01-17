using Core.Models.Request.SearchSuggestionRequest;
using Core.Models.Response.SearchSuggestionResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Services
{
    public interface ISearchSuggestionService
    {
       Task<SearchSuggestionResponse> SuggestAsync(SearchSuggestionRequest request);
    }
}
