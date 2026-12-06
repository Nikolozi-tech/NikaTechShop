using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public interface IProductService
    {
        Task<IReadOnlyList<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int id);

        Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm);

        Task<IReadOnlyList<Product>> FilterProductsAsync(decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortOrder, string? category);

        Task<Product> CreateProductAsync(Product product);

        Task<bool> UpdateProductAsync(int id, Product updatedProduct);

        Task<bool> DeleteProductAsync(int id);

    }

}
