using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Commands.Create;

public class CreateProductCommandHandler : IRequestHandler<CreateProductRequestDto, CreateProductResponseDto>
{
    private readonly IMapper _mapper;
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductIdentifierGenerator _productIdentifierGenerator;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(
        IMapper mapper,
        IRepository<Product> productRepository,
        IUnitOfWork unitOfWork,
        IProductIdentifierGenerator productIdentifierGenerator,
        ILogger<CreateProductCommandHandler> logger)
    {
        _mapper = mapper;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _productIdentifierGenerator = productIdentifierGenerator;
        _logger = logger;
    }

    public async Task<CreateProductResponseDto> Handle(CreateProductRequestDto request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request);

        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);        

        await _productRepository.AddAsync(product, cancellationToken);

        product.ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (product.Id > 0)
        {
            if (!IsValidProductIdentifier(product.ProductIdentifier))
            {
                await transaction.RollbackTransactionAsync(cancellationToken);
                _logger.LogError("Invalid product identifier generated: {ProductIdentifier} for Product: {ProductId} - {ProductName}. Rolling back transaction.", product.ProductIdentifier, product.Id, product.Name);
                throw new BusinessException($"Invalid product identifier: '{product.ProductIdentifier}'. Must be exactly 6 digits and not empty.");
            }
            _logger.LogInformation("Product created successfully with ID {ProductId} and Identifier {ProductIdentifier}.", product.Id, product.ProductIdentifier);
            await transaction.CommitTransactionAsync(cancellationToken);
        }
        else
        {
            await transaction.RollbackTransactionAsync(cancellationToken);
            _logger.LogError("Failed to create product: {ProductName}. Rolling back transaction.", product.Name);
            throw new Exception("Failed to create product.");
        }

        var response = _mapper.Map<CreateProductResponseDto>(product);

        return await Task.FromResult(response);
    }

    private bool IsValidProductIdentifier(string? identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || identifier.Length != 6)
            return false;

        return identifier.All(char.IsDigit);
    }
}
