using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Categories;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly NikaTechShopDbContext _context;

        public CategoryService(NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryResponse { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }

        public async Task<CategoryResponse> GetByIdAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponse { Id = c.Id, Name = c.Name })
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException($"Category with ID {id} was not found.");
        }

        public async Task<CategoryResponse> CreateAsync(CategoryRequest request)
        {
            var name = request.Name.Trim();

            await EnsureNameIsFreeAsync(name, exceptId: null);

            var category = new Category { Name = name };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryResponse { Id = category.Id, Name = category.Name };
        }

        public async Task<CategoryResponse> UpdateAsync(int id, CategoryRequest request)
        {
            var category = await _context.Categories.FindAsync(id)
                ?? throw new NotFoundException($"Category with ID {id} was not found.");

            var name = request.Name.Trim();

            await EnsureNameIsFreeAsync(name, exceptId: id);

            category.Name = name;
            await _context.SaveChangesAsync();

            return new CategoryResponse { Id = category.Id, Name = category.Name };
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id)
                ?? throw new NotFoundException($"Category with ID {id} was not found.");

            // IgnoreQueryFilters: soft-deleted products still point to the category in the database.
            var hasProducts = await _context.Products
                .IgnoreQueryFilters()
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                throw new ConflictException("Cannot delete a category that has products.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        private async Task EnsureNameIsFreeAsync(string name, int? exceptId)
        {
            var exists = await _context.Categories
                .AnyAsync(c => c.Name == name && c.Id != exceptId);

            if (exists)
            {
                throw new ConflictException($"Category '{name}' already exists.");
            }
        }
    }
}
