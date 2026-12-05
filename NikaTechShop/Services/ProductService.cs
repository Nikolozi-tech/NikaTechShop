using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop.", Price = 999.99m, StockQuantity = 10, Category = "Laptops"},
            new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone.", Price = 699.99m, StockQuantity = 20, Category = "Phones" },
            new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones.", Price = 199.99m, StockQuantity = 15, Category = "Sound" },
            new Product { Id = 4, Name = "Iphone 18", Description = "A high-performance Phone.", Price = 1100.99m, StockQuantity = 60, Category = "Phones" },
            new Product { Id = 5, Name = "Gaming Chair", Description = "Best Quality Chair", Price = 399.99m, StockQuantity = 13, Category = "Chairs" },
            new Product { Id = 6, Name = "Samsung Monitor", Description = "Best Refreshrate and High Performance", Price = 259.99m, StockQuantity = 9, Category = "Monitors" },
            new Product { Id = 7, Name = "PC Case", Description = "Modern Cover for Computers", Price = 99.99m, StockQuantity = 5, Category = "Attributes" },
            new Product { Id = 8, Name = "Monitor Stands", Description = "Rock Solid Stands", Price = 49.99m, StockQuantity = 60, Category = "Attributes" },
            new Product { Id = 9, Name = "Mouse Pad", Description = "Smooth Surface Mouse Pad", Price = 19.99m, StockQuantity = 100, Category = "Attributes" },
            new Product { Id = 10, Name = "Samsung Pad", Description = "Smooth Surface Mouse Pad", Price = 19.99m, StockQuantity = 100, Category = "Attributes" }
        };

        public IReadOnlyCollection<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public IReadOnlyCollection<Product> SearchProducts(string searchTerm)
        {

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return _products;
            }

            return _products
                .Where(p => p.Name.Contains(searchTerm))
                .ToList();
        }
        public IReadOnlyCollection<Product> FilterProducts(decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortOrder, string? category)
        {

            var products = _products.Where(p =>
        (!minPrice.HasValue || p.Price >= minPrice.Value) &&
        (!maxPrice.HasValue || p.Price <= maxPrice.Value) &&
        (string.IsNullOrWhiteSpace(category) || 
        p.Category.Equals(category,StringComparison.OrdinalIgnoreCase)));
        


                if (sortBy == "price")
                {
                    products = sortOrder == "desc"
                        ? products.OrderByDescending(p => p.Price)
                        : products.OrderBy(p => p.Price);
                }

                if (sortBy == "name")
                {
                    products = sortOrder == "desc"
                        ? products.OrderByDescending(p => p.Name)
                        : products.OrderBy(p => p.Name);
                }


            return products.ToList();
        }

        public Product CreateProduct(Product product)
        {
            if (_products.Any(p => p.Name.Equals(
                    product.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Product already exists.");
            }

            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);
            return product;

           
        }

        public bool UpdateProduct(int id, Product updatedProduct)
        {

           if (_products.Any(p =>
               p.Id != id &&
               p.Name.Equals(updatedProduct.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Product already exists.");
            }

            var existingProduct = GetProductById(id);
            if (existingProduct == null)
                return false;

            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.StockQuantity = updatedProduct.StockQuantity;

            return true;

            

        }

        public bool DeleteProduct(int id)
        {
            var existingProduct = GetProductById(id);
            if (existingProduct == null)
                return false;

            _products.Remove(existingProduct);
            return true;
        }
    }
}