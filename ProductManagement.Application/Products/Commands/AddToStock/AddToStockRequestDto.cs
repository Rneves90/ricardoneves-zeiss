using MediatR;
using ProductManagement.Application.Common.Dto;

namespace ProductManagement.Application.Products.Commands.AddToStock;

public record AddToStockRequestDto : BaseRequestDto, IRequest<bool>
{
    public int StockQuantity { get; set; }
}
