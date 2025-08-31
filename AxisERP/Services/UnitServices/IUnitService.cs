using AxisERP.DTOs.UnitDtos;

namespace AxisERP.Services.UnitServices
{
    public interface IUnitService
    {
        Task<string> CreateUnit(CreateUnitDto dto);
    }
}
