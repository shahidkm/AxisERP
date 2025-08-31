
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.ContraVoucherServices
{
    public interface IContraVoucherService
    {
        Task<string> CreateContraVoucher(CreateContraVoucherDto dto, Guid createdBy);
        Task<List<GetContraVoucherDto>> GetContraVouchers();
        Task<GetContraVoucherDto?> GetContraVoucherById(int id);
        Task<string> UpdateContraVoucher(UpdateContraVoucherDto dto, Guid modifiedBy);
        Task<string> DeleteContraVoucher(int id);
    }
}
