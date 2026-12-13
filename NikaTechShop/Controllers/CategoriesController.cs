using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO;
using NikaTechShop.Models;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly NikaTechShopDbContext _context;

        public CategoriesController (NikaTechShopDbContext context)
        {
             _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                 .Select(c => new
                 {
                     c.Id,
                     c.Name

                 })
                 .ToListAsync();
            return Ok(categories);
        }
        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var name = request.Name.Trim();
            var exists =  await _context.Categories.AnyAsync(c => c.Name == name);
            if (exists)
            {
                return Conflict("Category already exists");
            }

            var category = new Category
            {
                Name = name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = category.Id },
                new { category.Id, category.Name });
        }

        [HttpGet("{id}")] 

        public async Task<IActionResult> GetCategoryById( int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new { c.Id, c.Name })
                .FirstOrDefaultAsync();

                if (category == null)
            {
                return NotFound("Category was not Found");
            }
            return Ok(category);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateCategoryRequest request)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return NotFound("Category not found");
            }

            var name = request.Name.Trim();

            var exist = await _context.Categories
                .AnyAsync(c => c.Name == name && c.Id != id);
            if (exist)
                return Conflict("Category already exists");

            category.Name = name;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound("Category NotFound");
            }

            // category.Products is not loaded by FindAsync, so ask the database directly
            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                return Conflict("Cannot delete category that contains product");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{id}/product")]
        public async Task<IActionResult>  GetCategoryProducts(int id)
        {
            var CategoryExists =  await _context.Categories.AnyAsync(c => c.Id == id);
            if ( !CategoryExists)
            {
                return NotFound("Category doesnt exist");
            }

            var products = await _context.Products
                .Where(p => p.CategoryId == id)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    Description = p.Description,
                    StockQuantity = p.StockQuantity
                })
                .AsNoTracking()
                .ToListAsync();

            return Ok(products);

        }

    }
}
