using NikaTechShop.DTO;
using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public interface IProductService 
    {
        Task<Product?> GetProductByIdAsync(int id);

        Task<Product> CreateProductAsync(Product product);

        Task<bool> UpdateProductAsync(int id, Product updatedProduct);

        Task<bool> DeleteProductAsync(int id);

        Task<PagedResult<Product>> GetPagedAsync(ProductQueryParameters parameters);

    }

}