
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO;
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
        public IActionResult GetProductById(int id)
        {
            var product = _productService.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpGet("search")]
        public IActionResult SearchProducts(string searchTerm)
        {
            return Ok(_productService.SearchProducts(searchTerm.ToLower()));
        }

        [HttpGet("filter")]
        public IActionResult GetProducts(decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortOrder, string? category)
        {
            if (minPrice > maxPrice)
                return BadRequest("Invalid price range.");

            if (sortBy != null && sortBy != "price" && sortBy != "name")
                return BadRequest("Invalid sort option.");

            if (sortOrder != null && sortOrder != "asc" && sortOrder != "desc")
                return BadRequest("Invalid sort order.");

            return Ok(_productService.FilterProducts(minPrice, maxPrice, sortBy, sortOrder, category));
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity
            };

            try
            {
                var createdProduct = _productService.CreateProduct(product);

                var response = new ProductResponse
                {
                    Id = createdProduct.Id,
                    Name = createdProduct.Name,
                    Description = createdProduct.Description,
                    Price = createdProduct.Price,
                    StockQuantity = createdProduct.StockQuantity
                };

                return CreatedAtAction(nameof(GetProductById),
                    new { id = response.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, UpdateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity
            };

            try
            {
                var updatedProduct = _productService.UpdateProduct(id, product);

                if (!updatedProduct)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var deletedproduct = _productService.DeleteProduct(id);

            if (!deletedproduct)
                return NotFound();

            return NoContent();
        }
    }
}
