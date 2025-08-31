using AxisERP.Services.CompanyServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AxisERP.DTOs.CompanyDtos;
namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;
        public CompanyController(ICompanyService companyService)
        {
            _service = companyService;
        }

        [HttpPost("create-company")]
        public async Task<IActionResult> CreateCompany([FromForm] CreateCompanyDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // returns all validation errors
            }

            try
            {
                string response = await _service.CreateCompany(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
