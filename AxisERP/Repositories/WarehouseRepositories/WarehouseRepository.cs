using AxisERP.Data;
using AxisERP.DTOs.WarehouseDtos;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.WarehouseRepositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly AppDbContext _context;
        public WarehouseRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<string> CreateWarehouse(Warehouse warehouse)
        {
            await _context.Warehouses.AddAsync(warehouse);
            await _context.SaveChangesAsync();
            return ("Warehouse created successfully");
        }
        public async Task<List<Warehouse>> GetWarehouses()
        {
            var warehouses = await _context.Warehouses.ToListAsync();
            return warehouses;
        }

    }
}
