using AxisERP.DTOs.SaleDtos;
using AxisERP.Repositories.SaleRepositories;

namespace AxisERP.Services.SaleServices
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _repository;
        public SaleService(ISaleRepository saleRepository)
        {
            _repository = saleRepository;
        }

        public async Task<int> CreateSaleAsync(CreateSaleDto dto)
        {
            var response=await _repository.CreateSaleAsync(dto);
            return response;
        }
    }
}
