
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public class ProductService : IProductService
    {
        private readonly NikaTechShopDbContext _context;

        public ProductService(NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProductResponse>> GetPagedAsync(
            ProductQueryParameters parameters)
        {
            var query = _context.Products
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.SearchItem))
            {
                var searchTerm = parameters.SearchItem.Trim();

                query = query.Where(p => p.Name.Contains(searchTerm));
            }

            if (parameters.CategoryId.HasValue)
            {
                query = query.Where(
                    p => p.CategoryId == parameters.CategoryId.Value);
            }

            if (parameters.MinPrice.HasValue)
            {
                query = query.Where(
                    p => p.Price >= parameters.MinPrice.Value);
            }

            if (parameters.MaxPrice.HasValue)
            {
                query = query.Where(
                    p => p.Price <= parameters.MaxPrice.Value);
            }

            var totalCount = await query.CountAsync();

            var products = await query
                .OrderBy(p => p.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            return new PagedResult<ProductResponse>
            {
                Items = products,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductResponse> CreateProductAsync(Product product)
        {
            await EnsureCategoryExistsAsync(product.CategoryId);

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return await GetProductByIdAsync(product.Id)
                ?? throw new InvalidOperationException(
                    "Created product could not be retrieved.");
        }

        public async Task<bool> UpdateProductAsync(
            int id, Product updatedProduct)
        {
            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return false;
            }

            await EnsureCategoryExistsAsync(updatedProduct.CategoryId);

            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.StockQuantity = updatedProduct.StockQuantity;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.CategoryId = updatedProduct.CategoryId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return false;
            }

            var hasOrders = await _context.OrderItems
                .AnyAsync(oi => oi.ProductId == id);

            if (hasOrders)
            {
                throw new InvalidOperationException(
                    "Cannot delete a product that is part of an order.");
            }

            _context.Products.Remove(existingProduct);

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task EnsureCategoryExistsAsync(int categoryId)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId);

            if (!categoryExists)
            {
                throw new ArgumentException(
                    $"Category with ID {categoryId} does not exist.");
            }
        }
    }
}
