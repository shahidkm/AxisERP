using AxisERP.DTOs.CompanyDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.CompanyRepositories
{
    public interface ICompanyRepository
    {
        Task<string> CreateCompany(Company company);
    }
}
