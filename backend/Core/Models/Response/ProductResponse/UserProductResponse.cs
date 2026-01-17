using Core.Entities;


namespace Core.Models.Response.ProductResponse;

public class UserProductResponse(int id, string name, int status,
    string? description, int quantity,
    double? price,
    int cateId, int sizeId, string? image, Category? cate,Size? size)
{
    public int Id { get; set; } = id;

    public string Name { get; set; } = name;

    public int Status { get; set; } = status;
    public double? Price { get; set; } = price;
    public string? Description { get; set; } = description;

    public int Quantity { get; set; } = quantity;
    public int CateId { get; set; } = cateId;

    public int SizeId { get; set; } = sizeId;

    public string? Image { get; set; } = image;

    public virtual Category? Cate { get; set; } = cate;

    public virtual Size? Size { get; set; } = size;
}