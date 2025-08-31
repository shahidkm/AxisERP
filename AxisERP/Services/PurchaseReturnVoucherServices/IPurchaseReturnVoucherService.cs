using AxisERP.DTOs.PurchaseReturnVoucherDtos;
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.PurchaseReturnVoucherServices
{
    public interface IPurchaseReturnVoucherService
    {
        Task<string> CreatePurchaseReturnVoucher(CreatePurchaseReturnVoucherDto dto, Guid createdBy);
        Task<List<GetPurchaseReturnVoucherDto>> GetPurchaseReturnVouchers();
        Task<GetPurchaseReturnVoucherDto?> GetPurchaseReturnVoucherById(int id);
        Task<string> UpdatePurchaseReturnVoucher(UpdatePurchaseReturnVoucherDto dto, Guid modifiedBy);
        Task<string> DeletePurchaseReturnVoucher(int id);
    }
}
