
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.SalesVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesVoucherController : ControllerBase
    {
        private readonly ISalesVoucherService _service;
        public SalesVoucherController(ISalesVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSalesVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreateSalesVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetSalesVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetSalesVoucherById(id);
            if (data == null) return NotFound("Sales voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSalesVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdateSalesVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteSalesVoucher(id));
    }
}
