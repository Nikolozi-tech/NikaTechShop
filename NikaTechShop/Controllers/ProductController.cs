
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO;
using NikaTechShop.DTO.Common;
using NikaTechShop.Models;
using NikaTechShop.Services;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound(
                    ApiResponse<object>.ErrorResponse(
                        "Product not found."));
            }

            return Ok(
                ApiResponse<ProductResponse>.SuccessResponse(
                    product,
                    "Product retrieved successfully."));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] ProductQueryParameters parameters)
        {
            if (parameters.MinPrice.HasValue &&
                parameters.MaxPrice.HasValue &&
                parameters.MinPrice > parameters.MaxPrice)
            {
                return BadRequest(
                    ApiResponse<object>.ErrorResponse(
                        "Min price cannot be greater than MaxPrice."));
            }

            var result = await _productService.GetPagedAsync(parameters);

            return Ok(
                ApiResponse<PagedResult<ProductResponse>>.SuccessResponse(
                    result,
                    "Products retrieved successfully."));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };

            try
            {
                var createdProduct =
                    await _productService.CreateProductAsync(product);

                return CreatedAtAction(
                    nameof(GetProductById),
                    new { id = createdProduct.Id },
                    ApiResponse<ProductResponse>.SuccessResponse(
                        createdProduct,
                        "Product created successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    ApiResponse<object>.ErrorResponse(ex.Message));
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            UpdateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };

            try
            {
                var updated = await _productService
                    .UpdateProductAsync(id, product);

                if (!updated)
                {
                    return NotFound(
                        ApiResponse<object>.ErrorResponse(
                            "Product not found."));
                }

                return Ok(
                    ApiResponse<object>.SuccessResponse(
                        null,
                        "Product updated successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    ApiResponse<object>.ErrorResponse(ex.Message));
            }
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var deleted =
                    await _productService.DeleteProductAsync(id);

                if (!deleted)
                {
                    return NotFound(
                        ApiResponse<object>.ErrorResponse(
                            "Product not found."));
                }

                return Ok(
                    ApiResponse<object>.SuccessResponse(
                        null,
                        "Product deleted successfully."));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    ApiResponse<object>.ErrorResponse(ex.Message));
            }
        }
    }
}
