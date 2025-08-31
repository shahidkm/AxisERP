
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.PaymentVoucherRepositories;

namespace AxisERP.Services.PaymentVoucherServices
{
    public class PaymentVoucherService : IPaymentVoucherService
    {
        private readonly IPaymentVoucherRepository _repository;
        public PaymentVoucherService(IPaymentVoucherRepository repository) => _repository = repository;

        public Task<string> CreatePaymentVoucher(CreatePaymentVoucherDto dto, Guid createdBy) =>
            _repository.CreatePaymentVoucher(dto, createdBy);

        public Task<List<GetPaymentVoucherDto>> GetPaymentVouchers() =>
            _repository.GetPaymentVouchers();

        public Task<GetPaymentVoucherDto?> GetPaymentVoucherById(int id) =>
            _repository.GetPaymentVoucherById(id);

        public Task<string> UpdatePaymentVoucher(UpdatePaymentVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdatePaymentVoucher(dto, modifiedBy);

        public Task<string> DeletePaymentVoucher(int id) =>
            _repository.DeletePaymentVoucher(id);
    }
}
