using AxisERP.DTOs.UnitDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.UnitRepositories
{
    public interface IUnitRepository
    {
        Task<string>CreateUnit(Unit unit);
    }
}
