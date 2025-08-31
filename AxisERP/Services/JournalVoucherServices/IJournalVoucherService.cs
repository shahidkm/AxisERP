
using AxisERP.DTOs.VoucherDtos;

namespace AxisERP.Services.JournalVoucherServices
{
    public interface IJournalVoucherService
    {
        Task<string> CreateJournalVoucher(CreateJournalVoucherDto dto, Guid createdBy);
        Task<List<GetJournalVoucherDto>> GetJournalVouchers();
        Task<GetJournalVoucherDto?> GetJournalVoucherById(int id);
        Task<string> UpdateJournalVoucher(UpdateJournalVoucherDto dto, Guid modifiedBy);
        Task<string> DeleteJournalVoucher(int id);
    }
}
