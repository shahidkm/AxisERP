
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.PurchaseReturnVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReturnVoucherController : ControllerBase
    {
        private readonly IPurchaseReturnVoucherService _service;
        public PurchaseReturnVoucherController(IPurchaseReturnVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseReturnVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreatePurchaseReturnVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetPurchaseReturnVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetPurchaseReturnVoucherById(id);
            if (data == null) return NotFound("Purchase return voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdatePurchaseReturnVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdatePurchaseReturnVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeletePurchaseReturnVoucher(id));
    }
}
