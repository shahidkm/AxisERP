
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.SalesReturnVoucherServices
{
    public interface ISalesReturnVoucherService
    {
        Task<string> CreateSalesReturnVoucher(CreateSalesReturnVoucherDto dto, Guid createdBy);
        Task<List<GetSalesReturnVoucherDto>> GetSalesReturnVouchers();
        Task<GetSalesReturnVoucherDto?> GetSalesReturnVoucherById(int id);
        Task<string> UpdateSalesReturnVoucher(UpdateSalesReturnVoucherDto dto, Guid modifiedBy);
        Task<string> DeleteSalesReturnVoucher(int id);
    }
}
