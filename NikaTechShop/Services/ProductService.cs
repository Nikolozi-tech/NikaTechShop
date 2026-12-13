
using Microsoft.AspNetCore.Http.HttpResults;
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
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
            
        }       
            
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            var product =  await _context.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                throw new NotFoundException("Product not Found");
            }

            return product;
        }
   
        public async Task<Product> CreateProductAsync(Product product)
        {
            await EnsureCategoryExistsAsync(product.CategoryId);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // load the category so the response can include CategoryName
            await _context.Entry(product).Reference(p => p.Category).LoadAsync();

            return product;
        }

        public async Task<bool> UpdateProductAsync(int id, Product updatedProduct)
        {
            var  existingProduct =  await _context.Products.FindAsync(id);


            if(existingProduct == null)
            {
                return false;
            }

            // validate the NEW category, not the one the product already has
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
                return false;

            // OrderItem -> Product is Restrict, so the database would refuse this delete
            var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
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
                throw new ArgumentException($"Category with ID {categoryId} does not exist.");
            }
        }
    }
}
