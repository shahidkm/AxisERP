
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.PurchaseVoucherServices;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseVoucherController : ControllerBase
    {
        private readonly IPurchaseVoucherService _service;
        public PurchaseVoucherController(IPurchaseVoucherService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseVoucherDto dto, Guid createdBy)
        {
            var response = await _service.CreatePurchaseVoucher(dto, createdBy);
            return Ok(response);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetPurchaseVouchers();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetPurchaseVoucherById(id);
            if (response == null) return NotFound("Purchase voucher not found");
            return Ok(response);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdatePurchaseVoucherDto dto, Guid createdBy)
        {
            var response = await _service.UpdatePurchaseVoucher(dto, createdBy);
            return Ok(response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeletePurchaseVoucher(id);
            return Ok(response);
        }
    }
}
