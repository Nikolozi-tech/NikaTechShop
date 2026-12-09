
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO;
using NikaTechShop.Models;
using System.Reflection.Metadata.Ecma335;

namespace NikaTechShop.Services
{
    public class ProductService : IProductService
    {
        private readonly NikaTechShopDbContext _context;

        public ProductService (NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Product>> GetPagedAsync(ProductQueryParameters parameters)
        {
            IQueryable<Product> query = _context.Products.Include(p => p.Category).AsNoTracking();
            
            // search by product name
            if (!string.IsNullOrWhiteSpace(parameters.SearchItem))
            {
                var searchTerm = parameters.SearchItem.Trim();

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
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = products,
                TotalCount = totalCount,
                page = parameters.Page,
                pageSize = parameters.PageSize
            };
            
        }       
            
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        }
   
        public async Task<Product> CreateProductAsync(Product product)
        {
            var categoryExist = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);

            if (!categoryExist)
            {
                throw new ArgumentException("Invalid Category ID ");
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> UpdateProductAsync(int id, Product updatedProduct)
        {
            var  existingProduct =  await _context.Products.FindAsync(id);
           

            if(existingProduct == null)
            {
                return false;
            }

            var categoryExist = await _context.Categories
                .AnyAsync(c => c.Id == existingProduct.CategoryId);

            if (!categoryExist)
            {
                throw new ArgumentException("Invalid Category ID ");
            }

            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Category = updatedProduct.Category;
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
                return false;

            _context.Products.Remove(existingProduct);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
