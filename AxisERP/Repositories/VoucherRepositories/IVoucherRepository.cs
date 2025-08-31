using AxisERP.DTOs.VoucherDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.VoucherRepositories
{
    public interface IVoucherRepository
    {
        Task<string> CreateVoucherAsync(CreateVoucherDto dto);
        Task<List<Voucher>> GetAllVouchersByCompanyIdAsync(int companyId);
        Task<List<Voucher>> GetDifferentVouchersByCompanyIdAsync(int companyId, VoucherType voucherType);
        Task<List<Voucher>> DayBook(int companyId);
    }
}
