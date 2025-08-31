using AxisERP.DTOs.CustomerDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.CustomerRepositories
{
    public interface ICustomerRepository
    {
        Task<string> CreateCustomer(CreateCustomerDto createCustomerDto);
        Task<GetCustomerDto> GetCustomerById(int id);
        Task<List<GetCustomerDto>> GetCustomers();
        Task<string> CreateCustomerGroup(CustomerGroup grp);
        Task<List<CustomerGroup>> GetCustomerGroup();
        Task<CustomerGroup> GetCustomerGroupById(int id);
        Task<List<GetCunstomerGroupMembersDto>> GetCustomerGroupMembers();
    }
}
