using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Presenter.SearchSuggestion
{
    public class SearchSuggestionPresenter
    {
        public string? Input { get; set; }

        public int NumberOfProductSuggestion { get; set; }
    }

}