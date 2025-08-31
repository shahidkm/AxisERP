using AxisERP.DTOs.SaleDtos;
using AxisERP.Services.SaleServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _service;
        public SaleController(ISaleService saleService)
        {
            _service = saleService;
        }
        [HttpPost("create-sale")]
        public async Task<IActionResult>CreateSale(CreateSaleDto createSaleDto)
        {
            try
            {
                var response=await _service.CreateSaleAsync(createSaleDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
