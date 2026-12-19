using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Products;
using NikaTechShop.Models;
using NikaTechShop.Services.Products;

namespace NikaTechShop.Controllers
{
    // No try/catch here: the service throws NotFound/BadRequest exceptions
    // and GlobalExceptionMiddleware turns them into the right response.
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductQueryParameters parameters)
        {
            var result = await _productService.GetPagedAsync(parameters);

            return Ok(ApiResponse<PagedResult<ProductResponse>>.SuccessResponse(
                result,
                "Products retrieved successfully."));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            return Ok(ApiResponse<ProductResponse>.SuccessResponse(
                product,
                "Product retrieved successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductRequest request)
        {
            var product = await _productService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                ApiResponse<ProductResponse>.SuccessResponse(
                    product,
                    "Product created successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductRequest request)
        {
            var product = await _productService.UpdateAsync(id, request);

            return Ok(ApiResponse<ProductResponse>.SuccessResponse(
                product,
                "Product updated successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteAsync(id);

            return Ok(ApiResponse<object>.SuccessResponse(
                null,
                "Product deleted successfully."));
        }
    }
}
