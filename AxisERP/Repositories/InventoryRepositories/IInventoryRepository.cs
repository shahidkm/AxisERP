using AxisERP.Models;
using AxisERP.Repositories.VoucherRepositories;
namespace AxisERP.Repositories.InventoryRepositories
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<LedgerGroup>> GetAllLedgerGroupAsync();
        Task<LedgerGroup?> GetLedgerGroupByIdAsync(int id);
        Task<string> AddLedgerGroupAsync(LedgerGroup group);
        Task<string> UpdateLedgerGroupAsync(LedgerGroup group);
        Task<string> DeleteLedgerGroupAsync(int id);
        Task<IEnumerable<Ledger>> GetAllLedgerAsync();
        Task<Ledger?> GetLedgerByIdAsync(int id);
        Task<string> AddLedgerAsync(Ledger ledger);
        Task<string> UpdateLedgerAsync(Ledger ledger);
        Task<string> DeleteLedgerAsync(int id);
    }
}
