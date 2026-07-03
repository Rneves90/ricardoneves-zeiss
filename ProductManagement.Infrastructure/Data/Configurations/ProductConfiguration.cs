using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductManagement.Domain.Constants;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .ValueGeneratedOnAdd();

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(ProductConstants.NameMaxLength);

        builder.Property(p => p.Description)
               .HasMaxLength(ProductConstants.DescriptionMaxLength);

        builder.Property(p => p.Price)
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.StockQuantity)
               .HasDefaultValue(0);

        builder.Property(p => p.ProductIdentifier)            
               .IsRequired();

        builder.HasIndex(p => p.ProductIdentifier)
               .IsUnique()
               .HasDatabaseName("IX_Products_ProductIdentifier_Unique");
    }
}
