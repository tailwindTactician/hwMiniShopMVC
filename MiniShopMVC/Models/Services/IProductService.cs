using MiniShopMVC.Models;
using MiniShopMVC.Models.Entities;

namespace MiniShopMVC.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();
        Task<Product> AddProductAsync(ProductAddViewModel model);
        Task<Product> UpdateProductAsync(long id, ProductAddViewModel model);
        Task<Product> DeleteProductAsync(long id);
        Task<Product> GetProductByIdAsync(long id);
    }
}