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

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);

                entity.HasIndex(c => c.Name)
                .IsUnique();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                .IsUnique();

                entity.Property(u => u.PasswordHash)
                .IsRequired();

                entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(50);
            });

            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Cart>(c => c.UserId);

                entity.HasIndex(c => c.UserId)
                .IsUnique();

            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.items)
                .HasForeignKey(ci => ci.CartId);

                entity.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);

                entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique();
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

                entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId);

            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.UnitPrice)
                 .HasPrecision(18, 2);

                entity.Property(oi => oi.ProductName)
                .HasMaxLength(100)
                .IsRequired();

                entity.HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);

                entity.HasOne(oi => oi.Product)
               .WithMany()
               .HasForeignKey(oi => oi.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
