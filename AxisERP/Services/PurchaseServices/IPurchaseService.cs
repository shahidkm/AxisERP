using AxisERP.DTOs.PurchaseDto;

namespace AxisERP.Services.PurchaseServices
{
    public interface IPurchaseService
    {
        Task<int> CreatePurchaseAsync(CreatePurchaseDto dto);
    }
}
