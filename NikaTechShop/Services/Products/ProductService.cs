using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Products;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Products
{
    public class ProductService : IProductService
    {
        // One projection for every product query. Because it is an Expression,
        // EF still turns it into SQL and selects only these columns.
        private static readonly Expression<Func<Product, ProductResponse>> ToResponse =
            p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            };

        private readonly NikaTechShopDbContext _context;

        public ProductService(NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProductResponse>> GetPagedAsync(
            ProductQueryParameters parameters)
        {
            var query = _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var searchTerm = parameters.Search.Trim();

                query = query.Where(p => p.Name.Contains(searchTerm));
            }

            if (parameters.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);
            }

            if (parameters.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= parameters.MinPrice.Value);
            }

            if (parameters.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= parameters.MaxPrice.Value);
            }

            var totalCount = await query.CountAsync();

            var products = await query
                .OrderBy(p => p.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(ToResponse)
                .ToListAsync();

            return new PagedResult<ProductResponse>
            {
                Items = products,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(ToResponse)
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException($"Product with ID {id} was not found.");
        }

        public async Task<ProductResponse> CreateAsync(ProductRequest request)
        {
            await EnsureCategoryExistsAsync(request.CategoryId);

            var product = new Product();
            Apply(request, product);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(product.Id);
        }

        public async Task<ProductResponse> UpdateAsync(int id, ProductRequest request)
        {
            var product = await _context.Products.FindAsync(id)
                ?? throw new NotFoundException($"Product with ID {id} was not found.");

            await EnsureCategoryExistsAsync(request.CategoryId);

            Apply(request, product);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id)
                ?? throw new NotFoundException($"Product with ID {id} was not found.");

            // Soft delete: orders still point to this row, so it stays in the table.
            product.IsDeleted = true;

            // Nobody can buy a deleted product, so take it out of every cart.
            var cartItems = await _context.CartItems
                .Where(ci => ci.ProductId == id)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
        }

        private static void Apply(ProductRequest request, Product product)
        {
            product.Name = request.Name.Trim();
            product.Description = request.Description.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
        }

        private async Task EnsureCategoryExistsAsync(int categoryId)
        {
            if (!await _context.Categories.AnyAsync(c => c.Id == categoryId))
            {
                throw new BadRequestException($"Category with ID {categoryId} does not exist.");
            }
        }
    }
}
