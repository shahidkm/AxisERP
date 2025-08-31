using AxisERP.DTOs.WarehouseDtos;
using AxisERP.Services.WarehouseServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseService _service;

        public WarehouseController(IWarehouseService warehouseService)
        {
            _service = warehouseService;
        }
        [HttpPost("create-warehouse")]

        public async Task<IActionResult>CreateWarehouse(CreateWarehouseDto createWarehouseDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                string response=await _service.CreateWarehouse(createWarehouseDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-warehouses")]
        public async Task<IActionResult> GetWarehouses()
        {
            try
            {
                var warehouses=await _service.GetWarehouses();
                return Ok(warehouses);
            }
            catch (Exception ex)
            {
               return BadRequest (ex.Message);
            }
        }
    }
}
