namespace ProductManagement.Domain.Entities;

public class Product : BaseEntity
{
    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ProductIdentifier { get; set; }
}
