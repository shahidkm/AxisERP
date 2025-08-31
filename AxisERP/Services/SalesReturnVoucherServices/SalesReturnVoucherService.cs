
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.SalesReturnVoucherRepositories;

namespace AxisERP.Services.SalesReturnVoucherServices
{
    public class SalesReturnVoucherService : ISalesReturnVoucherService
    {
        private readonly ISalesReturnVoucherRepository _repository;
        public SalesReturnVoucherService(ISalesReturnVoucherRepository repository) => _repository = repository;

        public Task<string> CreateSalesReturnVoucher(CreateSalesReturnVoucherDto dto, Guid createdBy) =>
            _repository.CreateSalesReturnVoucher(dto, createdBy);

        public Task<List<GetSalesReturnVoucherDto>> GetSalesReturnVouchers() =>
            _repository.GetSalesReturnVouchers();

        public Task<GetSalesReturnVoucherDto?> GetSalesReturnVoucherById(int id) =>
            _repository.GetSalesReturnVoucherById(id);

        public Task<string> UpdateSalesReturnVoucher(UpdateSalesReturnVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdateSalesReturnVoucher(dto, modifiedBy);

        public Task<string> DeleteSalesReturnVoucher(int id) =>
            _repository.DeleteSalesReturnVoucher(id);
    }
}
