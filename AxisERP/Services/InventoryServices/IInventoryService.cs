using AxisERP.DTOs.InventoryDtos;
using AxisERP.Models;

namespace AxisERP.Services.InventoryServices
{
    public interface IInventoryService
    {
        Task<IEnumerable<LedgerGroup>> GetAllLedgerGroupAsync();
        Task<LedgerGroup?> GetLedgerGroupByIdAsync(int id);
        Task<string> AddLedgerGroupAsync(CreateLedgerGroupDto group);
        Task<string> UpdateLedgerGroupAsync(UpdateLedgerGroupDto group);
        Task<string> DeleteLedgerGroupAsync(int id);
        Task<IEnumerable<Ledger>> GetAllLedgerAsync();
        Task<Ledger?> GetLedgerByIdAsync(int id);
        Task<string> AddLedgerAsync(CreateLedgerDto ledger);
        Task<string> UpdateLedgerAsync(UpdateLedgerDto ledger);
        Task<string> DeleteLedgerAsync(int id);
    }
}
