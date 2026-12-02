using NikaTechShop.Models;

namespace NikaTechShop.Services
{
    public interface IProductService
    {
        IReadOnlyCollection<Product> GetAllProducts();
    }
}
