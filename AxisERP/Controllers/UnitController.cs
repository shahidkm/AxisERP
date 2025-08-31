using AxisERP.DTOs.UnitDtos;
using AxisERP.Services.UnitServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly IUnitService _service;
        public UnitController(IUnitService unit)
        {
            _service = unit;
        }
        [HttpPost("create-unit")]
        public async Task<IActionResult> CreateUnit(CreateUnitDto createUnitDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); // returns all validation errors
                }
                string response = await _service.CreateUnit(createUnitDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}