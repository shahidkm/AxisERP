
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.ReceiptVoucherRepositories;

namespace AxisERP.Services.ReceiptVoucherServices
{
    public class ReceiptVoucherService : IReceiptVoucherService
    {
        private readonly IReceiptVoucherRepository _repository;
        public ReceiptVoucherService(IReceiptVoucherRepository repository) => _repository = repository;

        public Task<string> CreateReceiptVoucher(CreateReceiptVoucherDto dto, Guid createdBy) =>
            _repository.CreateReceiptVoucher(dto, createdBy);

        public Task<List<GetReceiptVoucherDto>> GetReceiptVouchers() =>
            _repository.GetReceiptVouchers();

        public Task<GetReceiptVoucherDto?> GetReceiptVoucherById(int id) =>
            _repository.GetReceiptVoucherById(id);

        public Task<string> UpdateReceiptVoucher(UpdateReceiptVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdateReceiptVoucher(dto, modifiedBy);

        public Task<string> DeleteReceiptVoucher(int id) =>
            _repository.DeleteReceiptVoucher(id);
    }
}
