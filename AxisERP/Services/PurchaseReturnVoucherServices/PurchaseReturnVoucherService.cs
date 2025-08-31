
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.PurchaseReturnVoucherRepositories;

namespace AxisERP.Services.PurchaseReturnVoucherServices
{
    public class PurchaseReturnVoucherService : IPurchaseReturnVoucherService
    {
        private readonly IPurchaseReturnVoucherRepository _repository;
        public PurchaseReturnVoucherService(IPurchaseReturnVoucherRepository repository) => _repository = repository;

        public Task<string> CreatePurchaseReturnVoucher(CreatePurchaseReturnVoucherDto dto, Guid createdBy) =>
            _repository.CreatePurchaseReturnVoucher(dto, createdBy);

        public Task<List<GetPurchaseReturnVoucherDto>> GetPurchaseReturnVouchers() =>
            _repository.GetPurchaseReturnVouchers();

        public Task<GetPurchaseReturnVoucherDto?> GetPurchaseReturnVoucherById(int id) =>
            _repository.GetPurchaseReturnVoucherById(id);

        public Task<string> UpdatePurchaseReturnVoucher(UpdatePurchaseReturnVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdatePurchaseReturnVoucher(dto, modifiedBy);

        public Task<string> DeletePurchaseReturnVoucher(int id) =>
            _repository.DeletePurchaseReturnVoucher(id);
    }
}
