
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.SalesReturnVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReturnVoucherController : ControllerBase
    {
        private readonly ISalesReturnVoucherService _service;
        public SalesReturnVoucherController(ISalesReturnVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSalesReturnVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreateSalesReturnVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetSalesReturnVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetSalesReturnVoucherById(id);
            if (data == null) return NotFound("Sales return voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSalesReturnVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdateSalesReturnVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteSalesReturnVoucher(id));
    }
}
