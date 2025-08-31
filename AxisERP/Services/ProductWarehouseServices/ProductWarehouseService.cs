using AxisERP.DTOs.ProductWarehouseDtos;
using AxisERP.Models;
using AxisERP.Repositories.ProductWarehouseRepositories;

namespace AxisERP.Services.ProductWarehouseServices
{
    public class ProductWarehouseService : IProductWarehouseService
    {
        private readonly IProductWarehouseRepository _repository;

        public ProductWarehouseService(IProductWarehouseRepository productWarehouseRepository)
        {
            _repository = productWarehouseRepository;
        }

        public async Task<string> CreateProductWarehouse(CreateProductWarehouse productWarehouse)
        {
            var productwarehouse = new ProductWarehouse
            {
                ProductId = productWarehouse.ProductId,
                WarehouseId = productWarehouse.WarehouseId,
                Quantity = productWarehouse.Quantity
            };

            return await _repository.CreateProductWarehouse(productwarehouse);
        }

        public async Task<List<ProductWarehouse>> GetProductWarehouses()
        {
            return await _repository.GetProductWarehouses();
        }
    }
}
