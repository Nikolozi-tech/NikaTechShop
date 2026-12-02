using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public class ProductService : IProductService 
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop.", Price = 999.99m, StockQuantity = 10 },
            new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone.", Price = 699.99m, StockQuantity = 20 },
            new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones.", Price = 199.99m, StockQuantity = 15 }
        };

        public IReadOnlyCollection<Product> GetAllProducts()
        {
            return _products;
        }
    }

}
