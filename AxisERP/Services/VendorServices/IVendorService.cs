using AxisERP.DTOs.VendorDtos;

namespace AxisERP.Services.VendorServices
{
    public interface IVendorService
    {
        Task<string> CreateVendor(CreateVendorDto dto, int createdBy);
        Task<List<GetVendorDto>> GetVendors();
        Task<GetVendorDto> GetVendorById(int id);
        Task<string> UpdateVendor(UpdateVendorDto dto, int modifiedBy);
        Task<string> DeleteVendor(int id);
    }
}
