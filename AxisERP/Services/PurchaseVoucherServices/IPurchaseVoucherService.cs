using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.PurchaseVoucherServices
{
    public interface IPurchaseVoucherService
    {
        Task<string> CreatePurchaseVoucher(CreatePurchaseVoucherDto dto, Guid createdBy);
        Task<List<GetPurchaseVoucherDto>> GetPurchaseVouchers();
        Task<GetPurchaseVoucherDto?> GetPurchaseVoucherById(int id);
        Task<string> UpdatePurchaseVoucher(UpdatePurchaseVoucherDto dto, Guid modifiedBy);
        Task<string> DeletePurchaseVoucher(int id);
    }
}
