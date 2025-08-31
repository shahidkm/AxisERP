
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.ContraVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContraVoucherController : ControllerBase
    {
        private readonly IContraVoucherService _service;
        public ContraVoucherController(IContraVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateContraVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreateContraVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetContraVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetContraVoucherById(id);
            if (data == null) return NotFound("Contra voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateContraVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdateContraVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteContraVoucher(id));
    }
}
