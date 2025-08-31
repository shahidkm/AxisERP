using AxisERP.DTOs.SalesVoucherDtos;
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.SalesVoucherRepositories;

namespace AxisERP.Services.SalesVoucherServices
{
    public class SalesVoucherService : ISalesVoucherService
    {
        private readonly ISalesVoucherRepository _repository;
        public SalesVoucherService(ISalesVoucherRepository repository) => _repository = repository;

        public Task<string> CreateSalesVoucher(CreateSalesVoucherDto dto, Guid createdBy) =>
            _repository.CreateSalesVoucher(dto, createdBy);

        public Task<List<GetSalesVoucherDto>> GetSalesVouchers() =>
            _repository.GetSalesVouchers();

        public Task<GetSalesVoucherDto?> GetSalesVoucherById(int id) =>
            _repository.GetSalesVoucherById(id);

        public Task<string> UpdateSalesVoucher(UpdateSalesVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdateSalesVoucher(dto, modifiedBy);

        public Task<string> DeleteSalesVoucher(int id) =>
            _repository.DeleteSalesVoucher(id);
    }
}
