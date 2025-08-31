using AxisERP.DTOs.CustomerDtos;
using AxisERP.Services.CustomerServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AxisERP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;
        public CustomerController(ICustomerService customer)
        {
            _service = customer;
        }
        [HttpPost("create-customer")]
        public async Task<IActionResult>CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            try
            {
                string response=await _service.CreateCustomer(createCustomerDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("Get-customer")]
        public async Task<IActionResult> GetCustomerById(int Id)
        {
            try
            {
                var response = await _service.GetCustomerById(Id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get-customers")]
        public async Task<IActionResult> GetCustomers()
        {
            try
            {
                var response = await _service.GetCustomers();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("create-customer-group")]
        public async Task<IActionResult> CreateCustomerGroup(CreateCustomerGroupDto dto)
        {
            try
            {
                if (dto.GroupName == null) {

                    return BadRequest("Group name is required.");
                }
                string response = await _service.CreateCustomerGroup(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-customer-groups")]

        public async Task<IActionResult> GetCustomerGroups()
        {
            try
            {
                var response=await _service.GetCustomerGroup();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get-customer-group")]

        public async Task<IActionResult> GetCustomerGroupsById(int id)
        {
            try
            {
                var response = await _service.GetCustomerGroupById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get-customer-group-members")]

        public async Task<IActionResult> GetCustomerGroupMembers()
        {
            try
            {
                var response = await _service.GetCustomerGroupMembers();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
