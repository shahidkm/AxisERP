using AxisERP.DTOs.UnitDtos;
using AxisERP.Models;
using AxisERP.Repositories.UnitRepositories;

namespace AxisERP.Services.UnitServices
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _repository;
        public UnitService(IUnitRepository unit)
        {
            _repository = unit;
        }
        public async Task<string> CreateUnit(CreateUnitDto dto)
        {
            Unit unit = new Unit
            {
                Name = dto.Name,
                Description = dto.Description,
                Symbol=dto.Symbol,
                IsActive = dto.IsActive,
                EntryBy = dto.EntryBy,
            };
            string response = await _repository.CreateUnit(unit);
            return response;
        }
    }
}
