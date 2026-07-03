using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Infrastructure.Data;

public class SeedData
{

    private readonly IProductIdentifierGenerator _productIdentifierGenerator;

    public SeedData(IProductIdentifierGenerator productIdentifierGenerator)
    {
        _productIdentifierGenerator = productIdentifierGenerator;
    }

    public async Task SeedAsync(ApplicationDbContext context)
    {
        #region Products
        if (context.Products.Any())
        {
            return;
        }

        var products = new List<Product>
        {
            new Product
            {
                Name = "ZEISS Terra ED 10x42",
                Description = "Entry-level, waterproof outdoor binoculars with hydrophobic multicoating and SCHOTT ED glass.",
                Price = 650.00m,
                StockQuantity = 45,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Victory SF 10x42",
                Description = "Ultra-premium wildlife and birdwatching binoculars featuring 92% light transmission and an ErgoBalance design.",
                Price = 3070.00m,
                StockQuantity = 8,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Conquest HDX 8x42",
                Description = "High-performance, all-weather binoculars with advanced ergonomics and high-definition color fidelity.",
                Price = 1300.00m,
                StockQuantity = 15,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Victory Pocket 8x25",
                Description = "Compact, pocket-sized folding binoculars offering asymmetric construction for high-quality, mobile observation.",
                Price = 810.00m,
                StockQuantity = 22,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS SFL 10x30",
                Description = "Lightweight, high-performance binoculars utilizing the SmartFocus concept in an ultra-compact body shape.",
                Price = 1670.00m,
                StockQuantity = 12,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Otus 85mm f/1.4",
                Description = "High-end manual focus portrait lens with an advanced Planar design, optimized for high-resolution DSLRs.",
                Price = 2499.00m,
                StockQuantity = 3,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Batis 85mm f/1.8",
                Description = "Full-frame autofocus lens for mirrorless systems, featuring an integrated OLED display for focus distance and depth of field.",
                Price = 929.00m,
                StockQuantity = 18,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Loxia 21mm f/2.8",
                Description = "Super wide-angle manual focus lens designed explicitly for mirrorless electronic viewfinders with robust metal housing.",
                Price = 1089.00m,
                StockQuantity = 5,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Touit 32mm f/1.8",
                Description = "Standard focal length autofocus prime lens built specifically for APS-C sensor mirrorless cameras.",
                Price = 609.00m,
                StockQuantity = 14,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            },
            new Product
            {
                Name = "ZEISS Milvus 50mm f/1.4",
                Description = "Distagon-type manual focus standard lens offering exceptional flare control for professional video and landscape photography.",
                Price = 642.00m,
                StockQuantity = 11,
                ProductIdentifier = await _productIdentifierGenerator.GenerateNextIdentifierAsync(default)
            }

        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        #endregion
    }
}
