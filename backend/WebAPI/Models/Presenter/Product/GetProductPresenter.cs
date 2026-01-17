namespace Presentation.Models.Presenter.Product
{
    public class GetProductPresenter
    {
        public int? PageSize {  get; set; }
        public int? PageIndex { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public int? Status { get; set; }
    }
}
