using AutoMapper;
using Core.Interfaces.Services;
using Core.Models.Request.SearchSuggestionRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models.Presenter.SearchSuggestion;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class SeachSuggestionController(IMapper mapper, ISearchSuggestionService suggestService ): ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("suggest")]
        public async Task<IActionResult> Suggest([FromQuery] SearchSuggestionPresenter pre)
        {
            var model = mapper.Map<SearchSuggestionRequest>(pre); 
            var result = await suggestService.SuggestAsync(model);
            return Ok(result);  
        }
    }
}
