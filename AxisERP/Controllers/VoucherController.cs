using AxisERP.DTOs.VoucherDtos;
using AxisERP.Models;
using AxisERP.Repositories.VoucherRepositories;
using AxisERP.Services.VoucherServices;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private readonly IVoucherService _voucherService;

        public VoucherController(IVoucherService voucherService)
        {
            _voucherService = voucherService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateVoucher([FromBody] CreateVoucherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _voucherService.CreateVoucherAsync(dto);
            return Ok(new { message = result });
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<List<Voucher>>> GetAllVouchers(int companyId)
        {
            var vouchers = await _voucherService.GetAllVouchersByCompanyIdAsync(companyId);
            return Ok(vouchers);
        }

        [HttpGet("company/{companyId}/type/{voucherType}")]
        public async Task<ActionResult<List<Voucher>>> GetDifferentVouchers(int companyId, VoucherType voucherType)
        {
            var vouchers = await _voucherService.GetDifferentVouchersByCompanyIdAsync(companyId, voucherType);
            return Ok(vouchers);
        }

        [HttpGet("daybook/{companyId}")]
        public async Task<ActionResult<List<Voucher>>> GetDayBook(int companyId)
        {
            var vouchers = await _voucherService.DayBook(companyId);
            return Ok(vouchers);
        }
    }
}
