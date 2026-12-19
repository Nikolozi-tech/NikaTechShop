using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NikaTechShop.Models;

namespace NikaTechShop.Data.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> entity)
        {
            entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId);

            entity.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);

            entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique();

            // Matches the Product filter: a cart never shows a deleted product.
            entity.HasQueryFilter(ci => !ci.Product.IsDeleted);
        }
    }
}
