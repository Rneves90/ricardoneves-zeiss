using MediatR;
using ProductManagement.Application.Common.Dto;

namespace ProductManagement.Application.Products.Commands.DecrementStock;

public record DecrementStockRequestDto : BaseRequestDto, IRequest<bool>
{
    public int StockQuantity { get; set; }
}

