using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Products;

namespace NikaTechShop.Services.Products
{
    // Takes and returns DTOs only: controllers never see the Product entity.
    public interface IProductService
    {
        Task<PagedResult<ProductResponse>> GetPagedAsync(ProductQueryParameters parameters);

        Task<ProductResponse> GetByIdAsync(int id);

        Task<ProductResponse> CreateAsync(ProductRequest request);

        Task<ProductResponse> UpdateAsync(int id, ProductRequest request);

        Task DeleteAsync(int id);
    }
}
