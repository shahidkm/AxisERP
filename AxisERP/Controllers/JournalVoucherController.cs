
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Services.JournalVoucherServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalVoucherController : ControllerBase
    {
        private readonly IJournalVoucherService _service;
        public JournalVoucherController(IJournalVoucherService service) => _service = service;

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateJournalVoucherDto dto, Guid createdBy)
            => Ok(await _service.CreateJournalVoucher(dto, createdBy));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetJournalVouchers());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetJournalVoucherById(id);
            if (data == null) return NotFound("Journal voucher not found");
            return Ok(data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateJournalVoucherDto dto, Guid createdBy)
            => Ok(await _service.UpdateJournalVoucher(dto, createdBy));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteJournalVoucher(id));
    }
}
