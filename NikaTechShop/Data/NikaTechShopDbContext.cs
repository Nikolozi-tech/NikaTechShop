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

        }
    }
}
