using MediatR;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.AddToStock;

public class AddToStockCommandHandler : IRequestHandler<AddToStockRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AddToStockCommandHandler> _logger;


    public AddToStockCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork,
        ILogger<AddToStockCommandHandler> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(AddToStockRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found, on 'Add to stock' action.", request.Id);
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        product.StockQuantity += request.StockQuantity;

        _repository.Update(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Added {StockQuantity} to stock for product with ID {ProductId}. New stock quantity: {NewStockQuantity}.", request.StockQuantity, product.Id, product.StockQuantity);

        return await Task.FromResult(true);
    }
}
