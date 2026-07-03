using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Infrastructure.Data.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        return await _context.Products.Where(p => p.Name.Contains(name)).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByStockLevelAsync(int stockMin, int stockMax)
    {
        return await _context.Products.Where(p => p.StockQuantity >= stockMin && p.StockQuantity <= stockMax).ToListAsync();
    }
}
