using AxisERP.DTOs.VendorDtos;
using AxisERP.Repositories.VendorRepositories;

namespace AxisERP.Services.VendorServices
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repository;
        public VendorService(IVendorRepository repository)
        {
            _repository = repository;
        }

        public Task<string> CreateVendor(CreateVendorDto dto, int createdBy) =>
            _repository.CreateVendor(dto, createdBy);

        public Task<List<GetVendorDto>> GetVendors() =>
            _repository.GetVendors();

        public Task<GetVendorDto> GetVendorById(int id) =>
            _repository.GetVendorById(id);

        public Task<string> UpdateVendor(UpdateVendorDto dto, int modifiedBy) =>
            _repository.UpdateVendor(dto, modifiedBy);

        public Task<string> DeleteVendor(int id) =>
            _repository.DeleteVendor(id);
    }
}
