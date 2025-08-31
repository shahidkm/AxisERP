using AxisERP.DTOs.ProductDtos;
using AxisERP.Models;

namespace AxisERP.Services.ProductServices
{
    public interface IProductService
    {
        Task<string> CreateProduct(CreateProductDto createProductDto);
        Task<List<Product>> GetProducts();
        Task<Product> GetProductById(int productId);
        Task<bool> CheckProduct(int id);
    }
}
