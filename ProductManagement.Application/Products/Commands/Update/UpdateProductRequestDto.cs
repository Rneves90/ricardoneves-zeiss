using MediatR;

namespace ProductManagement.Application.Products.Commands.Update;

public record UpdateProductRequestDto : IRequest<bool>
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}

