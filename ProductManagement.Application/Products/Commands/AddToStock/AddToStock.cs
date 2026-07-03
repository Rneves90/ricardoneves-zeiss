using MediatR;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.AddToStock;

public class AddToStockCommandHandler : IRequestHandler<AddToStockRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddToStockCommandHandler(IRepository<Product> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AddToStockRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        product.StockQuantity += request.StockQuantity;

        _repository.Update(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await Task.FromResult(true);
    }
}
