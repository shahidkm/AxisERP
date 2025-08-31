
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.ContraVoucherRepositories;

namespace AxisERP.Services.ContraVoucherServices
{
    public class ContraVoucherService : IContraVoucherService
    {
        private readonly IContraVoucherRepository _repository;
        public ContraVoucherService(IContraVoucherRepository repository) => _repository = repository;

        public Task<string> CreateContraVoucher(CreateContraVoucherDto dto, Guid createdBy) =>
            _repository.CreateContraVoucher(dto);

        public Task<List<GetContraVoucherDto>> GetContraVouchers() =>
            _repository.GetContraVouchers();

        public Task<GetContraVoucherDto?> GetContraVoucherById(int id) =>
            _repository.GetContraVoucherById(id);

        public Task<string> UpdateContraVoucher(UpdateContraVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdateContraVoucher(dto, modifiedBy);

        public Task<string> DeleteContraVoucher(int id) =>
            _repository.DeleteContraVoucher(id);
    }
}
