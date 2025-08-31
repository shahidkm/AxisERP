using AxisERP.DTOs.VendorDtos;
using AxisERP.Services.VendorServices;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _service;
        public VendorController(IVendorService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateVendorDto dto)
        {
            var response = await _service.CreateVendor(dto, 1); // 1 = logged-in user Id (replace later with auth user)
            return Ok(response);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetVendors();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetVendorById(id);
            if (response == null) return NotFound("Vendor not found");
            return Ok(response);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateVendorDto dto)
        {
            var response = await _service.UpdateVendor(dto, 1);
            return Ok(response);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteVendor(id);
            return Ok(response);
        }
    }
}
