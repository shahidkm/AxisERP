
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.PaymentVoucherServices
{
    public interface IPaymentVoucherService
    {
        Task<string> CreatePaymentVoucher(CreatePaymentVoucherDto dto, Guid createdBy);
        Task<List<GetPaymentVoucherDto>> GetPaymentVouchers();
        Task<GetPaymentVoucherDto?> GetPaymentVoucherById(int id);
        Task<string> UpdatePaymentVoucher(UpdatePaymentVoucherDto dto, Guid modifiedBy);
        Task<string> DeletePaymentVoucher(int id);
    }
}
