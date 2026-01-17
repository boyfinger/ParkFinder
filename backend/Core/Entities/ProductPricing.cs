namespace Core.Entities;

public partial class ProductPricing
{
    public ProductPricing(double reqStandardPrice, string pricingStandard, int reqProductId)
    {
        this.Price = reqStandardPrice;
        this.PricingType = pricingStandard; 
        this.ProductId = reqProductId;
    }

    public ProductPricing()
    {
    }

    public int PricingId { get; set; }

    public int? ProductId { get; set; }

    public double? Price { get; set; }

    public string? PricingType { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual Product? Product { get; set; }
}
