using AxisERP.DTOs.CategoryDtos;
using AxisERP.DTOs.ProductWarehouseDtos;
using AxisERP.Models;

namespace AxisERP.Services.ProductWarehouseServices
{
    public interface IProductWarehouseService
    {
        Task<string> CreateProductWarehouse(CreateProductWarehouse productWarehouse);
        Task<List<ProductWarehouse>> GetProductWarehouses();
    }
}
