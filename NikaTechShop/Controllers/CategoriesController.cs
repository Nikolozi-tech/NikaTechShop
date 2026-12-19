using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Categories;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Products;
using NikaTechShop.Models;
using NikaTechShop.Services.Categories;
using NikaTechShop.Services.Products;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public CategoriesController(
            ICategoryService categoryService,
            IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(ApiResponse<IReadOnlyList<CategoryResponse>>.SuccessResponse(
                categories,
                "Categories retrieved successfully."));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            return Ok(ApiResponse<CategoryResponse>.SuccessResponse(
                category,
                "Category retrieved successfully."));
        }

        // Reuses the product search instead of a second copy of the query,
        // so this endpoint gets paging and filters too.
        [HttpGet("{id:int}/products")]
        public async Task<IActionResult> GetCategoryProducts(
            int id,
            [FromQuery] ProductQueryParameters parameters)
        {
            await _categoryService.GetByIdAsync(id);

            parameters.CategoryId = id;

            var products = await _productService.GetPagedAsync(parameters);

            return Ok(ApiResponse<PagedResult<ProductResponse>>.SuccessResponse(
                products,
                "Products retrieved successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryRequest request)
        {
            var category = await _categoryService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = category.Id },
                ApiResponse<CategoryResponse>.SuccessResponse(
                    category,
                    "Category created successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CategoryRequest request)
        {
            var category = await _categoryService.UpdateAsync(id, request);

            return Ok(ApiResponse<CategoryResponse>.SuccessResponse(
                category,
                "Category updated successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteAsync(id);

            return Ok(ApiResponse<object>.SuccessResponse(
                null,
                "Category deleted successfully."));
        }
    }
}
