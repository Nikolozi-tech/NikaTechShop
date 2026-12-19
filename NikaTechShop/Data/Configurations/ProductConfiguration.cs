using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NikaTechShop.Models;

namespace NikaTechShop.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> entity)
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            // Optimistic concurrency: EF adds "WHERE StockQuantity = <value we read>" to the UPDATE.
            // If another order changed the stock in between, SaveChanges throws
            // DbUpdateConcurrencyException instead of overwriting it.
            entity.Property(p => p.StockQuantity)
                .IsConcurrencyToken();

            // Soft delete: every query skips deleted products automatically.
            // Use IgnoreQueryFilters() to see them.
            entity.HasQueryFilter(p => !p.IsDeleted);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
