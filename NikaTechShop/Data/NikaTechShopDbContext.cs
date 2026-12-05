using Microsoft.EntityFrameworkCore;
using NikaTechShop.Models;

namespace NikaTechShop.Data
{
    public class NikaTechShopDbContext : DbContext
    {
        public NikaTechShopDbContext(DbContextOptions<NikaTechShopDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(p => p.Description)
                .HasMaxLength(500);

                entity.Property(p => p.Price)
                .HasPrecision(18, 2);
            });
        }
    }
}
