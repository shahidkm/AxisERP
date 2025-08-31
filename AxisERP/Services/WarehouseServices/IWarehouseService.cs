using AxisERP.DTOs.ProductWarehouseDtos;
using AxisERP.DTOs.WarehouseDtos;
using AxisERP.Models;

namespace AxisERP.Services.WarehouseServices
{
    public interface IWarehouseService
    {
        Task<string> CreateWarehouse(CreateWarehouseDto createWarehouseDto);
        Task<List<Warehouse>> GetWarehouses();
    }
}
