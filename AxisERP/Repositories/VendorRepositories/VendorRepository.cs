using AxisERP.Data;
using AxisERP.DTOs.VendorDtos;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.VendorRepositories
{
    public class VendorRepository : IVendorRepository
    {
        private readonly AppDbContext _context;
        public VendorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateVendor(CreateVendorDto dto, int createdBy)
        {
            Vendor vendor = new Vendor
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                TRN = dto.TRN,
                CRNumber = dto.CRNumber,
                ContactPerson = dto.ContactPerson,
                ContactDesignation = dto.ContactDesignation,
                IBAN = dto.IBAN,
                BankName = dto.BankName,
                PaymentTerms = dto.PaymentTerms,
                Currency = dto.Currency,
                Country = dto.Country,
                City = dto.City,
                Region = dto.Region,
                Pobox = dto.Pobox,
                CreatedBy = createdBy
            };

            await _context.Vendors.AddAsync(vendor);
            await _context.SaveChangesAsync();
            return "✅ Vendor created successfully";
        }

        public async Task<List<GetVendorDto>> GetVendors()
        {
            return await _context.Vendors.Select(v => new GetVendorDto
            {
                VendorId = v.VendorId,
                Name = v.Name,
                Email = v.Email,
                Phone = v.Phone,
                Address = v.Address,
                TRN = v.TRN,
                CRNumber = v.CRNumber,
                ContactPerson = v.ContactPerson,
                ContactDesignation = v.ContactDesignation,
                IBAN = v.IBAN,
                BankName = v.BankName,
                PaymentTerms = v.PaymentTerms,
                Currency = v.Currency,
                Country = v.Country,
                City = v.City,
                Region = v.Region,
                Pobox = v.Pobox,
                IsActive = v.IsActive
            }).ToListAsync();
        }

        public async Task<GetVendorDto> GetVendorById(int id)
        {
            return await _context.Vendors
                .Where(v => v.VendorId == id)
                .Select(v => new GetVendorDto
                {
                    VendorId = v.VendorId,
                    Name = v.Name,
                    Email = v.Email,
                    Phone = v.Phone,
                    Address = v.Address,
                    TRN = v.TRN,
                    CRNumber = v.CRNumber,
                    ContactPerson = v.ContactPerson,
                    ContactDesignation = v.ContactDesignation,
                    IBAN = v.IBAN,
                    BankName = v.BankName,
                    PaymentTerms = v.PaymentTerms,
                    Currency = v.Currency,
                    Country = v.Country,
                    City = v.City,
                    Region = v.Region,
                    Pobox = v.Pobox,
                    IsActive = v.IsActive
                }).FirstOrDefaultAsync();
        }

        public async Task<string> UpdateVendor(UpdateVendorDto dto, int modifiedBy)
        {
            var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.VendorId == dto.VendorId);
            if (vendor == null) return "❌ Vendor not found";

            vendor.Name = dto.Name;
            vendor.Email = dto.Email;
            vendor.Phone = dto.Phone;
            vendor.Address = dto.Address;
            vendor.TRN = dto.TRN;
            vendor.CRNumber = dto.CRNumber;
            vendor.ContactPerson = dto.ContactPerson;
            vendor.ContactDesignation = dto.ContactDesignation;
            vendor.IBAN = dto.IBAN;
            vendor.BankName = dto.BankName;
            vendor.PaymentTerms = dto.PaymentTerms;
            vendor.Currency = dto.Currency;
            vendor.Country = dto.Country;
            vendor.City = dto.City;
            vendor.Region = dto.Region;
            vendor.Pobox = dto.Pobox;
            vendor.IsActive = dto.IsActive;
            vendor.ModifiedBy = modifiedBy;
            vendor.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return "✅ Vendor updated successfully";
        }

        public async Task<string> DeleteVendor(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null) return "❌ Vendor not found";

            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
            return "✅ Vendor deleted successfully";
        }
    }
}
