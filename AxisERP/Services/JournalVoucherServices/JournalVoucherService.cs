
using AxisERP.DTOs.VoucherDtos;
using AxisERP.Repositories.JournalVoucherRepositories;

namespace AxisERP.Services.JournalVoucherServices
{
    public class JournalVoucherService : IJournalVoucherService
    {
        private readonly IJournalVoucherRepository _repository;
        public JournalVoucherService(IJournalVoucherRepository repository) => _repository = repository;

        public Task<string> CreateJournalVoucher(CreateJournalVoucherDto dto, Guid createdBy) =>
            _repository.CreateJournalVoucher(dto, createdBy);

        public Task<List<GetJournalVoucherDto>> GetJournalVouchers() =>
            _repository.GetJournalVouchers();

        public Task<GetJournalVoucherDto?> GetJournalVoucherById(int id) =>
            _repository.GetJournalVoucherById(id);

        public Task<string> UpdateJournalVoucher(UpdateJournalVoucherDto dto, Guid modifiedBy) =>
            _repository.UpdateJournalVoucher(dto, modifiedBy);

        public Task<string> DeleteJournalVoucher(int id) =>
            _repository.DeleteJournalVoucher(id);
    }
}
