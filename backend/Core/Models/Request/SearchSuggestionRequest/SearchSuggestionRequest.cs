using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.SearchSuggestionRequest
{
    public class SearchSuggestionRequest
    {
        public string? Input { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Standard Price must be a non-negative number.")]
        public int NumberOfProductSuggestion { get; set; }
    }
}
