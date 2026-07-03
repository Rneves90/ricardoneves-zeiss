using MediatR;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.DecrementStock;

public class DecrementStockCommandHandler : IRequestHandler<DecrementStockRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DecrementStockCommandHandler(IRepository<Product> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DecrementStockRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        if (product.StockQuantity - request.StockQuantity < 0)
        {
            throw new BusinessException($"Decrementing {request.StockQuantity} to the current stock ({product.StockQuantity}) will result in a negative value. Please readjust value to decrement.");
        }

        product.StockQuantity -= request.StockQuantity;

        _repository.Update(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await Task.FromResult(true);
    }
}
