
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.PaymentVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentVoucherController : ControllerBase
    {
        private readonly IPaymentVoucherService _service;
        public PaymentVoucherController(IPaymentVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePaymentVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreatePaymentVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetPaymentVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetPaymentVoucherById(id);
            if (data == null) return NotFound("Payment voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdatePaymentVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdatePaymentVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeletePaymentVoucher(id));
    }
}
