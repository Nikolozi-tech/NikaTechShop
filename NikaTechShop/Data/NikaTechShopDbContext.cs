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
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Each entity has its own IEntityTypeConfiguration class in Data/Configurations.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NikaTechShopDbContext).Assembly);
        }
    }
}
