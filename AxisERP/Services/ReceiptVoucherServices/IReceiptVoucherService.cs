
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.ReceiptVoucherServices
{
    public interface IReceiptVoucherService
    {
        Task<string> CreateReceiptVoucher(CreateReceiptVoucherDto dto, Guid createdBy);
        Task<List<GetReceiptVoucherDto>> GetReceiptVouchers();
        Task<GetReceiptVoucherDto?> GetReceiptVoucherById(int id);
        Task<string> UpdateReceiptVoucher(UpdateReceiptVoucherDto dto, Guid modifiedBy);
        Task<string> DeleteReceiptVoucher(int id);
    }
}
