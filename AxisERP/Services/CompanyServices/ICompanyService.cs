using AxisERP.DTOs.CompanyDtos;

namespace AxisERP.Services.CompanyServices
{
    public interface ICompanyService
    {
        Task<string> CreateCompany(CreateCompanyDto createCompanyDto);
    }
}
