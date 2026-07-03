using MediatR;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.Delete;

public record DeleteProductCommand(int Id) : IRequest<bool>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteProductCommandHandler> _logger;

    public DeleteProductCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteProductCommandHandler> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found, on 'Delete product' action.", request.Id);
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        _repository.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Product with ID {ProductId} deleted successfully.", request.Id);

        return await Task.FromResult(true);
    }
}
