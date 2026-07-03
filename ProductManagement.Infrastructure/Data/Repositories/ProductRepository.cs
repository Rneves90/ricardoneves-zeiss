using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Interfaces;

namespace ProductManagement.Infrastructure.Data.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string? name = null, string? productIdentifier = null)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name!.Contains(name));

        if (!string.IsNullOrWhiteSpace(productIdentifier))
            query = query.Where(p => p.ProductIdentifier == productIdentifier);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByStockLevelAsync(int stockMin, int stockMax)
    {
        return await _context.Products.Where(p => p.StockQuantity >= stockMin && p.StockQuantity <= stockMax).ToListAsync();
    }
}
