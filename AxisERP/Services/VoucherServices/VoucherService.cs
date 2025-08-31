using AxisERP.DTOs.VoucherDtos;
using AxisERP.Models;
using AxisERP.Repositories.VoucherRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AxisERP.Services.VoucherServices
{
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _voucherRepository;

        public VoucherService(IVoucherRepository voucherRepository)
        {
            _voucherRepository = voucherRepository;
        }

        public async Task<string> CreateVoucherAsync(CreateVoucherDto dto)
        {
            return await _voucherRepository.CreateVoucherAsync(dto);
        }

        public async Task<List<Voucher>> GetAllVouchersByCompanyIdAsync(int companyId)
        {
            return await _voucherRepository.GetAllVouchersByCompanyIdAsync(companyId);
        }

        public async Task<List<Voucher>> GetDifferentVouchersByCompanyIdAsync(int companyId, VoucherType voucherType)
        {
            return await _voucherRepository.GetDifferentVouchersByCompanyIdAsync(companyId, voucherType);
        }

        public async Task<List<Voucher>> DayBook(int companyId)
        {
            return await _voucherRepository.DayBook(companyId);
        }
    }
}
