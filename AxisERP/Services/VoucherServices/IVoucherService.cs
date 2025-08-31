using AxisERP.DTOs.VoucherDtos;
using AxisERP.Models; // Assuming Voucher model is in Models
using AxisERP.Repositories.VoucherRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AxisERP.Services.VoucherServices
{
    public interface IVoucherService
    {
        Task<string> CreateVoucherAsync(CreateVoucherDto dto);
        Task<List<Voucher>> GetAllVouchersByCompanyIdAsync(int companyId);
        Task<List<Voucher>> GetDifferentVouchersByCompanyIdAsync(int companyId, VoucherType voucherType);
        Task<List<Voucher>> DayBook(int companyId);
    }
}
