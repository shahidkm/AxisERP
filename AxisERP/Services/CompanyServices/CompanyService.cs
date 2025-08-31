using AxisERP.DTOs.CompanyDtos;
using AxisERP.Models;
using AxisERP.Repositories.CompanyRepositories;
using AxisERP.Services.ImageServices;

namespace AxisERP.Services.CompanyServices
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        private readonly IImageService _imageService;

        public CompanyService(ICompanyRepository companyRepository, IImageService imageService)
        {
            _repository = companyRepository;
            _imageService = imageService;
        }

        public async Task<string> CreateCompany(CreateCompanyDto dto)
        {
            ////string imageUrl = await _imageService.SaveImageAsync(dto.Image);
            //Console.Write(imageUrl);

            //if (string.IsNullOrWhiteSpace(imageUrl))
            //    throw new ArgumentException("Image is required");

            var company = new Company
            {
                UserId = dto.UserId,

                // Basic Info
                Name = dto.Name,
                Address = dto.Address,
                Emirate = dto.Emirate,
                Country = dto.Country,
                City = dto.City,
                ZipCode = dto.ZipCode,

                // Contact
                Phone = dto.Phone,
                Email = dto.Email,
                Website = dto.Website,
                ContactPerson = dto.ContactPerson,

                // UAE Legal Info
                TradeLicenseNumber = dto.TradeLicenseNumber,
                TradeLicenseExpiry = dto.TradeLicenseExpiry,
                ChamberOfCommerceNumber = dto.ChamberOfCommerceNumber,
                VATNumber = dto.VATNumber,
                IsVATRegistered = dto.IsVATRegistered,

                // Optional Indian Tax Info
                GSTIN = dto.GSTIN,
                PAN = dto.PAN,

                // Financial Info
                FinancialYearFrom = dto.FinancialYearFrom,
                BooksBeginFrom = dto.BooksBeginFrom,
                BaseCurrency = dto.BaseCurrency,

                // Image
                //Image = imageUrl
            };

            return await _repository.CreateCompany(company);
        }
    }
}
