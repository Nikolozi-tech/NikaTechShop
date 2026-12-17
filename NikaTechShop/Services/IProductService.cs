
using NikaTechShop.DTO;
using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public interface IProductService
    {
        Task<ProductResponse?> GetProductByIdAsync(int id);

        Task<ProductResponse> CreateProductAsync(Product product);

        Task<bool> UpdateProductAsync(int id, Product updatedProduct);

        Task<bool> DeleteProductAsync(int id);

        Task<PagedResult<ProductResponse>> GetPagedAsync(
            ProductQueryParameters parameters);
    }
}
