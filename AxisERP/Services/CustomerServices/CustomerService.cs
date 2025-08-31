using AxisERP.DTOs.CustomerDtos;
using AxisERP.Models;
using AxisERP.Repositories.CustomerRepositories;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Services.CustomerServices
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        public CustomerService(ICustomerRepository customer)
        {
            _repository= customer;
        }
        public async Task<string> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            string response = await _repository.CreateCustomer(createCustomerDto);
            return response;
        }

        public async Task<GetCustomerDto> GetCustomerById(int id)
        {
            var response=await _repository.GetCustomerById(id);
            return response;
        }

        public async Task<List<GetCustomerDto>> GetCustomers()
        {
            var response=await _repository.GetCustomers();
            return response;
        }
        public async Task<string> CreateCustomerGroup(CreateCustomerGroupDto createCustomerGroupDto)
        {
            CustomerGroup group = new CustomerGroup
            {
                
                GroupName = createCustomerGroupDto.GroupName ?? "Unnamed Group",
                Description = createCustomerGroupDto.Description ?? "Not specified",

                GroupType = createCustomerGroupDto.GroupType ?? "General",
                Industry = createCustomerGroupDto.Industry ?? "Not specified",

                MemberCount = createCustomerGroupDto.MemberCount ?? 0,
                TotalRevenue = createCustomerGroupDto.TotalRevenue ?? 0.0m,
                AverageOrderValue = createCustomerGroupDto.AverageOrderValue ?? 0.0m,

                IsActive = createCustomerGroupDto.IsActive ?? true,
                PriorityLevel = createCustomerGroupDto.PriorityLevel ?? 3,

                PreferredCommunicationChannel = createCustomerGroupDto.PreferredCommunicationChannel ?? "Email",
                Notes = createCustomerGroupDto.Notes ?? null,

                CreatedDate = DateTime.UtcNow, 
                ModifiedDate = null,
                CreatedBy = createCustomerGroupDto.CreatedBy ?? "System",
                ModifiedBy = null,

                CustomerGroupMembers = new List<CustomerGroupMember>()
            };
            string response=await _repository.CreateCustomerGroup(group);
            return response;

        }
        public async Task<List<CustomerGroup>> GetCustomerGroup()
        {
            return await _repository.GetCustomerGroup();
        }
        public async Task<CustomerGroup> GetCustomerGroupById(int id)
        {
            return await _repository.GetCustomerGroupById(id);
        }
        public async Task<List<GetCunstomerGroupMembersDto>> GetCustomerGroupMembers()
        {
            return await _repository.GetCustomerGroupMembers();
            
        }
    }
}
