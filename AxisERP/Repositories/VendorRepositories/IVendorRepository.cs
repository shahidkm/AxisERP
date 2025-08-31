using AxisERP.DTOs.VendorDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.VendorRepositories
{
    public interface IVendorRepository
    {
        Task<string> CreateVendor(CreateVendorDto dto, int createdBy);
        Task<List<GetVendorDto>> GetVendors();
        Task<GetVendorDto> GetVendorById(int id);
        Task<string> UpdateVendor(UpdateVendorDto dto, int modifiedBy);
        Task<string> DeleteVendor(int id);
    }
}
