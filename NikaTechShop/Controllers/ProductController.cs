using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]

        public IActionResult GetAllProducts()
        {
            var products = _productService.GetAllProducts();
            return Ok(products);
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
            return Ok(_productService.SearchProducts(searchTerm));
        }

        [HttpGet]
        [HttpGet]
        public IActionResult GetAllProducts(decimal? minPrice, decimal? maxPrice, string? sortBy, string? sortOrder)
        {
            if (minPrice > maxPrice)
                return BadRequest("Invalid price range.");

            if (sortBy != null && sortBy != "price" && sortBy != "name")
                return BadRequest("Invalid sort option.");

            if (sortOrder != null && sortOrder != "asc" && sortOrder != "desc")
                return BadRequest("Invalid sort order.");

            return Ok(_productService.FilterProducts(minPrice, maxPrice, sortBy, sortOrder));
        }

    }
}
