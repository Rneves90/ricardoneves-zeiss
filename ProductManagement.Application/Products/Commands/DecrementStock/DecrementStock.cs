using MediatR;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.DecrementStock;

public class DecrementStockCommandHandler : IRequestHandler<DecrementStockRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DecrementStockCommandHandler> _logger;

    public DecrementStockCommandHandler(
        IRepository<Product> repository, 
        IUnitOfWork unitOfWork,
        ILogger<DecrementStockCommandHandler> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(DecrementStockRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found, on 'Decrement stock' action.", request.Id);
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        if (product.StockQuantity - request.StockQuantity < 0)
        {
            _logger.LogWarning("Decrementing {StockQuantity} to the current stock ({CurrentStock}) will result in a negative value, on 'Decrement stock' action.", request.StockQuantity, product.StockQuantity);
            throw new BusinessException($"Decrementing {request.StockQuantity} to the current stock ({product.StockQuantity}) will result in a negative value. Please readjust value to decrement.");
        }

        product.StockQuantity -= request.StockQuantity;

        _repository.Update(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Stock decremented successfully for product with ID {ProductId}. New stock quantity: {NewStockQuantity}", request.Id, product.StockQuantity);

        return await Task.FromResult(true);
    }
}
