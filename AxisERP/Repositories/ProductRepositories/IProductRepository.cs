using AxisERP.DTOs.ProductDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.ProductRepositories
{
    public interface IProductRepository
    {
        Task<string> CreateProduct(Product product);
        Task<List<Product>> GetProducts();
        Task<Product> GetProductById(int productId);
        Task<bool> CheckProduct(int id);
    }
}
