using AxisERP.DTOs.WarehouseDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.WarehouseRepositories
{
    public interface IWarehouseRepository
    {
        Task<string> CreateWarehouse(Warehouse warehouse);
        Task<List<Warehouse>> GetWarehouses();
    }
}
