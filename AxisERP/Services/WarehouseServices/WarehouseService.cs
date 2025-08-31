using AxisERP.DTOs.WarehouseDtos;
using AxisERP.Models;
using AxisERP.Repositories.WarehouseRepositories;
namespace AxisERP.Services.WarehouseServices
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _repository;
        public WarehouseService(IWarehouseRepository warehouseRepository)
        {
            _repository = warehouseRepository;
        }

        public async Task<string> CreateWarehouse(CreateWarehouseDto createWarehouseDto)
        {
            Warehouse warehouse = new Warehouse
            {
                Name = createWarehouseDto.Name,
                Code = createWarehouseDto.Code,
                Address = createWarehouseDto.Address,
                ContactPerson = createWarehouseDto.ContactPerson,
                Phone = createWarehouseDto.Phone,
                Email = createWarehouseDto.Email,
                IsMainWarehouse = createWarehouseDto.IsMainWarehouse,
            };
            string response=await _repository.CreateWarehouse(warehouse);
            return response;
        }

        public async Task<List<Warehouse>> GetWarehouses()
        {
            var warehouses=await _repository.GetWarehouses();
            return warehouses;
        }
    }
}
