using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Application.Products.Validations;

public class ProductValidationMethods
{
    private readonly IRepository<Product> _productRepository;
    public ProductValidationMethods(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> ProductIdExistsInDatabaseAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);

        return product != null;

    }
}
