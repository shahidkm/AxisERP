using AxisERP.DTOs.CustomerDtos;
using AxisERP.Models;

namespace AxisERP.Services.CustomerServices
{
    public interface ICustomerService
    {
        Task<string> CreateCustomer(CreateCustomerDto createCustomerDto);
        Task<GetCustomerDto>GetCustomerById(int id);
        Task<List<GetCustomerDto>> GetCustomers();
        Task<string>CreateCustomerGroup(CreateCustomerGroupDto createCustomerGroupDto);
        Task<List<CustomerGroup>> GetCustomerGroup();
        Task<CustomerGroup> GetCustomerGroupById(int id);
        Task<List<GetCunstomerGroupMembersDto>> GetCustomerGroupMembers();
    }
}
