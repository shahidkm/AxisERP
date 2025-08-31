using AxisERP.DTOs.ProductDtos;
using AxisERP.Services.ProductServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService productService)
        {
            _service = productService;
        }
        [HttpPost("create-product")]

        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                string response = await _service.CreateProduct(createProductDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            }

        [HttpGet("get-product")]

        public async Task<IActionResult> GetProduct()
        {
            try
            {
                var products=await _service.GetProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get-product{Id}")]

        public async Task<IActionResult> GetProductById(int Id )
        {
            try
            {
                var products = await _service.GetProductById(Id);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
