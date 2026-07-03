using ProductManagement.Domain.Entities;

namespace ProductManagement.Infrastructure.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> SearchProductsAsync(string? name = null, string? productIdentifier = null);
    Task<IEnumerable<Product>> GetProductsByStockLevelAsync(int stockMin, int stockMax);
}
