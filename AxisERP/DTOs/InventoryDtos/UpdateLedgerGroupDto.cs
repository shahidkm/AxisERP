using AxisERP.Models;

namespace AxisERP.DTOs.InventoryDtos
{
    public class UpdateLedgerGroupDto
    {
        public int Id { get; set; }

        // Name of the group (e.g., Sundry Debtors, Cash-in-Hand, Sales Accounts)
        public string Name { get; set; }

        // Nature of group: Asset, Liability, Income, Expense
        public LedgerNature Nature { get; set; }

        // Parent group (for hierarchy, e.g., "Current Assets" → "Cash-in-Hand")
        public int? ParentGroupId { get; set; }
        public LedgerGroup ParentGroup { get; set; }

        // Indicates if this group affects gross profit (P&L) or Balance Sheet
        //public bool IsProfitAndLossGroup { get; set; }

        // For display ordering
 
        public Guid EntryBy { get; set; }
    }
}
