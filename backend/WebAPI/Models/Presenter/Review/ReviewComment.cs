namespace Presentation.Models.Presenter.Review
{
    public class ReviewComment
    {
        public List<string> LikedFeatures { get; set; } = new List<string>();
        public List<string> FeaturesToBeImproved { get; set; } = new List<string>();
        public string AdditionalComments { get; set; } = string.Empty;
    }
}
