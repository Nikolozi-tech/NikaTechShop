using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public interface IProductService
    {
        IReadOnlyCollection<Product> GetAllProducts();

        Product? GetProductById(int id);

        IReadOnlyCollection<Product> SearchProducts(string searchTerm);

        IReadOnlyCollection<Product> FilterProducts(decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortOrder, string? category);

        Product CreateProduct(Product product);

        bool UpdateProduct(int id, Product updatedProduct);

        bool DeleteProduct(int id);


    }
}
