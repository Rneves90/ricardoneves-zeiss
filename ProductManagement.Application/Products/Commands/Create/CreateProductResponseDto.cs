using ProductManagement.Application.Common.Dto;

namespace ProductManagement.Application.Products.Commands.Create;

public record CreateProductResponseDto : BaseResponseDto
{
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ProductIdentifier { get; set; }
}

