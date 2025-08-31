using AxisERP.DTOs.SaleDtos;

namespace AxisERP.Services.SaleServices
{
    public interface ISaleService
    {
        Task<int> CreateSaleAsync(CreateSaleDto dto);
    }
}
