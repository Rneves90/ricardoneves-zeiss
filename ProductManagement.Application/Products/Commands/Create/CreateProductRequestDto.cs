using MediatR;

namespace ProductManagement.Application.Products.Commands.Create;

public record CreateProductRequestDto : IRequest<CreateProductResponseDto>
{
    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}
