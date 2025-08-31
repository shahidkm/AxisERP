using AxisERP.DTOs.ProductDtos;
using AxisERP.Repositories.ProductRepositories;
using AxisERP.Models;
namespace AxisERP.Services.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository productRepository)
        {
            _repository = productRepository;
        }
        public async Task<string> CreateProduct(CreateProductDto createProductDto)
        {
            Product product = new Product
            {
                Name = createProductDto.Name,
                SKU = createProductDto.SKU,
                CategoryId = createProductDto.CategoryId,
                UnitId = createProductDto.UnitId,
                CostPrice = createProductDto.CostPrice,
                SellingPrice = createProductDto.SellingPrice,
                IsActive = createProductDto.IsActive,
                Stock= createProductDto.Stock,
           
            };
            string response = await _repository.CreateProduct(product);
            return response;
        }

        public async Task<List<Product>> GetProducts()
        {
            var response = await _repository.GetProducts();
            return response;
        }
        public async Task<Product> GetProductById(int productId)
        {
            Product response=await _repository.GetProductById(productId);
            return response;
        }
        public async Task<bool> CheckProduct(int id)
        {
            bool product=await _repository.CheckProduct(id);
            return product;
        }
    }
}
