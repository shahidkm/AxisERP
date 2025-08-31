using AxisERP.Data;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;
namespace AxisERP.Repositories.InventoryRepositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private AppDbContext _context;
        public InventoryRepository(AppDbContext appDbContext )
        {
            _context = appDbContext;
        }
        public async Task<IEnumerable<LedgerGroup>> GetAllLedgerGroupAsync()
        {
            return await _context.LedgerGroups.ToListAsync();
        }

        public async Task<LedgerGroup?> GetLedgerGroupByIdAsync(int id)
        {
            return await _context.LedgerGroups.FindAsync(id);
        }

        public async Task<string> AddLedgerGroupAsync(LedgerGroup group)
        {
            _context.LedgerGroups.Add(group);
            await _context.SaveChangesAsync();
            return ("Ledger group created successfully");
        }

        public async Task<string> UpdateLedgerGroupAsync(LedgerGroup group)
        {
            _context.LedgerGroups.Update(group);
            await _context.SaveChangesAsync();
            return ("Ledger group updated successfully");
        }

        public async Task<string> DeleteLedgerGroupAsync(int id)
        {
            var group = await _context.LedgerGroups.FindAsync(id);
            if (group != null)
            {
                _context.LedgerGroups.Remove(group);
                await _context.SaveChangesAsync();
                return ("Ledger group removed successfully");
            }
            return ("Ledger group not found");
        }
        public async Task<IEnumerable<Ledger>> GetAllLedgerAsync()
        {
            return await _context.Ledgers.Include(x => x.LedgerGroup).ToListAsync();
        }
        public async Task<Ledger?> GetLedgerByIdAsync(int id)
        {
            var ledger = await _context.Ledgers.FirstOrDefaultAsync(x => x.Id == id);
            return ledger;
        }

        public async Task<string> AddLedgerAsync(Ledger ledger)
        {
            _context.Ledgers.Add(ledger);
            await _context.SaveChangesAsync();
            return ("Ledger created successfully");
        }

        public async Task<string> UpdateLedgerAsync(Ledger ledger)
        {
            _context.Ledgers.Update(ledger);
            await _context.SaveChangesAsync();
            return ("Ledger updated Successfully");
        }

        public async Task<string> DeleteLedgerAsync(int id)
        {
            var ledger = await _context.Ledgers.FindAsync(id);
            if (ledger != null)
            {
                _context.Ledgers.Remove(ledger);
                await _context.SaveChangesAsync();
                return ("Ledger created successfully");
            }
            return ("Ledger not found.");
        }
    }
}
