using ProductManagement.Domain.Entities;

namespace ProductManagement.Infrastructure.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByNameAsync(string name);
    Task<IEnumerable<Product>> GetProductsByStockLevelAsync(int stockMin, int stockMax);
}
