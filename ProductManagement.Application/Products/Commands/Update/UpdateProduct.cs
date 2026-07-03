using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.Update;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductRequestDto, bool>
{
    private readonly IRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateProductCommandHandler>_logger;

    public UpdateProductCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UpdateProductCommandHandler> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateProductRequestDto request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found, on 'Update product' action.", request.Id);
            throw new NotFoundException($"{nameof(Product)} with {nameof(Product.Id)} {request.Id} does not exist.");
        }

        _mapper.Map(request, product);

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product with ID {ProductId} updated successfully.", request.Id);

        return await Task.FromResult(true);
    }
}
