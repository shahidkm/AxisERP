using AxisERP.Data;
using AxisERP.DTOs.ProductWarehouseDtos;
using AxisERP.Services.ProductServices;
using AxisERP.Services.ProductWarehouseServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductWarehouseController : ControllerBase
    {
        private readonly IProductWarehouseService _productWarehouseService;
        private readonly IProductService _service;
        public ProductWarehouseController(IProductWarehouseService productWarehouseService,IProductService product)
        {
            _productWarehouseService = productWarehouseService;
            _service = product;
        }
        [HttpPost("create-product-warehouse")]
        public async Task<IActionResult>CreateProductWarehouse(CreateProductWarehouse createProductWarehouse)
        {
            try
            {
                bool product = await _service.CheckProduct(createProductWarehouse.ProductId);
                if (!product)
                {
                    return NotFound("Product not found");
                }
             string response=await _productWarehouseService.CreateProductWarehouse(createProductWarehouse);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get-product-warehouses")]

        public async Task<IActionResult> GetProductWarehouses()
        {
            try
            {
                var productWarehouses = await _productWarehouseService.GetProductWarehouses();
                return Ok(productWarehouses);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
