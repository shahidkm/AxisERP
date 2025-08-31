using AxisERP.DTOs.PurchaseDto;
using AxisERP.Repositories.PurchaseRepositories;

namespace AxisERP.Services.PurchaseServices
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _repository;
        public PurchaseService(IPurchaseRepository purchaseRepository)
        {
            _repository = purchaseRepository;
        }

        public async  Task<int> CreatePurchaseAsync(CreatePurchaseDto dto)
        {
            int response=await _repository.CreatePurchaseAsync(dto);
            return response;
        }
    }
}
