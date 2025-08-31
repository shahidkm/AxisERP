using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.SalesVoucherServices
{
    public interface ISalesVoucherService
    {
        Task<string> CreateSalesVoucher(CreateSalesVoucherDto dto, Guid createdBy);
        Task<List<GetSalesVoucherDto>> GetSalesVouchers();
        Task<GetSalesVoucherDto?> GetSalesVoucherById(int id);
        Task<string> UpdateSalesVoucher(UpdateSalesVoucherDto dto, Guid modifiedBy);
        Task<string> DeleteSalesVoucher(int id);
    }
}
