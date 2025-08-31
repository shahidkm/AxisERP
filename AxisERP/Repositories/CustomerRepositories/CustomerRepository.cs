using AxisERP.Data;
using AxisERP.DTOs.CustomerDtos;
using AxisERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.CustomerRepositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private AppDbContext _context;
        public CustomerRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<string> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            if (createCustomerDto == null)
                return "❌ Invalid request";

            // 1️⃣ Create and save Customer
            var customer = new Customer
            {
                // Basic Info
                Name = createCustomerDto.Name,
                Phone = createCustomerDto.Phone,
                Email = createCustomerDto.Email,
                Address = createCustomerDto.Address,

                // Gulf-Specific Legal/Tax Info
                TRN = createCustomerDto.TRN,
                CRNumber = createCustomerDto.CRNumber,
                CivilId = createCustomerDto.CivilId,
                PassportNumber = createCustomerDto.PassportNumber,
                Nationality = createCustomerDto.Nationality,

                // Business Info
                CompanyName = createCustomerDto.CompanyName,
                Industry = createCustomerDto.Industry,
                ContactPerson = createCustomerDto.ContactPerson,
                ContactDesignation = createCustomerDto.ContactDesignation,

                // Financial Info
                IBAN = createCustomerDto.IBAN,
                BankName = createCustomerDto.BankName,
                PaymentTerms = createCustomerDto.PaymentTerms,
                Currency = createCustomerDto.Currency,

                // Location
                Country = createCustomerDto.Country,
                City = createCustomerDto.City,
                Pobox = createCustomerDto.Pobox,
                Region = createCustomerDto.Region,

                // Compliance
                IsVatRegistered = createCustomerDto.IsVatRegistered,
                VatRegistrationDate = createCustomerDto.VatRegistrationDate,

                // Audit
                CreatedBy = 1,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync(); // ✅ ensures CustomerId is generated

            // 2️⃣ Add Customer to a Group (only if provided)
            if (createCustomerDto.CustomerGroupId > 0)
            {
                var membership = new CustomerGroupMember
                {
                    CustomerId = customer.CustomerId,                  // ✅ FK now exists
                    CustomerGroupId = createCustomerDto.CustomerGroupId,
                    Role = "Member",
                    IsActive = true,
 
                };

                await _context.CustomerGroupMembers.AddAsync(membership);
                await _context.SaveChangesAsync();
            }

            return "Customer created successfully";
        }

        public async Task<List<GetCustomerDto>> GetCustomers()
        {
            var response = await _context.Customers
      .Select(c => new GetCustomerDto
      {
          // Basic Info
          Name = c.Name,
          Phone = c.Phone,
          Email = c.Email,
          Address = c.Address,

          // Gulf-Specific Legal/Tax Info
          TRN = c.TRN,
          CRNumber = c.CRNumber,
          CivilId = c.CivilId,
          PassportNumber = c.PassportNumber,
          Nationality = c.Nationality,

          // Business Details
          CompanyName = c.CompanyName,
          Industry = c.Industry,
          ContactPerson = c.ContactPerson,
          ContactDesignation = c.ContactDesignation,

          // Financial Info
          IBAN = c.IBAN,
          BankName = c.BankName,
          PaymentTerms = c.PaymentTerms,
          Currency = c.Currency,

          // Location Info
          Country = c.Country,
          City = c.City,
          Pobox = c.Pobox,
          Region = c.Region,

          // Compliance
          IsVatRegistered = c.IsVatRegistered,
          VatRegistrationDate = c.VatRegistrationDate,

          // Status
          IsActive = c.IsActive
      })
      .ToListAsync();
            return response;

        }

        public async Task<GetCustomerDto> GetCustomerById(int id)
        {
            var customer = await _context.Customers
     .Where(c => c.CustomerId == id) // filter on entity
     .Select(c => new GetCustomerDto
     {
         // Basic Info
         Name = c.Name,
         Phone = c.Phone,
         Email = c.Email,
         Address = c.Address,

         // Gulf-Specific Legal/Tax Info
         TRN = c.TRN,
         CRNumber = c.CRNumber,
         CivilId = c.CivilId,
         PassportNumber = c.PassportNumber,
         Nationality = c.Nationality,

         // Business Details
         CompanyName = c.CompanyName,
         Industry = c.Industry,
         ContactPerson = c.ContactPerson,
         ContactDesignation = c.ContactDesignation,

         // Financial Info
         IBAN = c.IBAN,
         BankName = c.BankName,
         PaymentTerms = c.PaymentTerms,
         Currency = c.Currency,

         // Location Info
         Country = c.Country,
         City = c.City,
         Pobox = c.Pobox,
         Region = c.Region,

         // Compliance
         IsVatRegistered = c.IsVatRegistered,
         VatRegistrationDate = c.VatRegistrationDate,

         // Status
         IsActive = c.IsActive
     })
     .FirstOrDefaultAsync();
            return customer;
        }

        public async Task<string> CreateCustomerGroup(CustomerGroup grp)
        {
            await _context.CustomerGroups.AddAsync(grp);
            await _context.SaveChangesAsync();
            return ("Customer group created successfully.");
        }
        public async Task<List<CustomerGroup>> GetCustomerGroup()
        {
            List<CustomerGroup> groups = await _context.CustomerGroups
     
      .ToListAsync();
            return groups;
        }

        public async Task<CustomerGroup> GetCustomerGroupById(int id)
        {
            CustomerGroup group=await _context.CustomerGroups.FirstOrDefaultAsync(g=>g.CustomerGroupId== id);
            return group;
        }

        public async Task<List<GetCunstomerGroupMembersDto>> GetCustomerGroupMembers()
        {
            List<GetCunstomerGroupMembersDto> groups = await _context.CustomerGroupMembers.Select(c=>new GetCunstomerGroupMembersDto
            {
                CustomerGroupMemberId = c.CustomerGroupMemberId,
                CustomerName=c.Customer.Name,
                CustomerGroupName=c.CustomerGroup.GroupName

            }).ToListAsync();


            return groups;
        }
    }
}
