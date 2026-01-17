using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Presenter.Product
{
    public class ProductFormPresenter
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public int Quantity { get; set; }
        public int NumOfOrders { get; set; }
        public double Rating { get; set; }

        public double StandardPrice { get; set; }

        public double? SalePrice { get; set; }

        public string? Image { get; set; }

        public int CateId { get; set; }

        public int SizeId { get; set; }

        public int Status { get; set; } = 1;
    }
}
