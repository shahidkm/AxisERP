using AxisERP.DTOs.PurchaseVoucherDtos;
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.PurchaseVoucherRepositories;

namespace AxisERP.Services.PurchaseVoucherServices
{
    public class PurchaseVoucherService : IPurchaseVoucherService
    {
        private readonly IPurchaseVoucherRepository _repository;
        public PurchaseVoucherService(IPurchaseVoucherRepository repository)
        {
            _repository = repository;
        }

        public Task<string> CreatePurchaseVoucher(CreatePurchaseVoucherDto dto, Guid createdBy) =>
            _repository.CreatePurchaseVoucher(dto, createdBy);

        public Task<List<GetPurchaseVoucherDto>> GetPurchaseVouchers() =>
            _repository.GetPurchaseVouchers();

        public Task<GetPurchaseVoucherDto?> GetPurchaseVoucherById(int id) =>
            _repository.GetPurchaseVoucherById(id);

        public Task<string> UpdatePurchaseVoucher(UpdatePurchaseVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdatePurchaseVoucher(dto, modifiedBy);

        public Task<string> DeletePurchaseVoucher(int id) =>
            _repository.DeletePurchaseVoucher(id);
    }
}
