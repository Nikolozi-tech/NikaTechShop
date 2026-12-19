using NikaTechShop.DTO.Categories;

namespace NikaTechShop.Services.Categories
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllAsync();

        Task<CategoryResponse> GetByIdAsync(int id);

        Task<CategoryResponse> CreateAsync(CategoryRequest request);

        Task<CategoryResponse> UpdateAsync(int id, CategoryRequest request);

        Task DeleteAsync(int id);
    }
}
