using AxisERP.Models;

namespace AxisERP.DTOs.InventoryDtos
{
    public class CreateLedgerGroupDto
    {
        public string Name { get; set; }

        // Nature of group: Asset, Liability, Income, Expense
        public LedgerNature Nature { get; set; }

        // Parent group (for hierarchy, e.g., "Current Assets" → "Cash-in-Hand")
        public int? ParentGroupId { get; set; }
        public Guid EntryBy { get; set; }
    }
}
