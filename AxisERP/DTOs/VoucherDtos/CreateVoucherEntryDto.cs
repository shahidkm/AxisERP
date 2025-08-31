using AxisERP.Models;
using AxisERP.Repositories.VoucherRepositories;
namespace AxisERP.DTOs.VoucherDtos
{
    public class CreateVoucherEntryDto
    {
        public int LedgerId { get; set; }
        public EntryType EntryType { get; set; }
        public decimal Amount { get; set; }
    }
}
