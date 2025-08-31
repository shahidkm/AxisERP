using AxisERP.Data;
using AxisERP.DTOs.UnitDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.UnitRepositories
{
    public class UnitRepository : IUnitRepository
    {
        private readonly AppDbContext _context;
        public UnitRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<string> CreateUnit(Unit unit)
        {
            await _context.Units.AddAsync(unit);
            await _context.SaveChangesAsync();
            return ("Unit created successfully");
        }
    }
}
