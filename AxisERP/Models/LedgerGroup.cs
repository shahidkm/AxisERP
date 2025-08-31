//using System.Text.Json.Serialization;

//namespace AxisERP.Models
//{
//    public enum LedgerNature
//    {
//        Asset = 1,
//        Liability = 2,
//        Income = 3,
//        Expense = 4
//    }

//    public class LedgerGroup
//    {
//        public int Id { get; set; }

//        // Name of the group (e.g., Sundry Debtors, Cash-in-Hand, Sales Accounts)
//        public string Name { get; set; }

//        // Nature of group: Asset, Liability, Income, Expense
//        public LedgerNature Nature { get; set; }

//        // Parent group (for hierarchy, e.g., "Current Assets" → "Cash-in-Hand")
//        public int? ParentGroupId { get; set; }
//        public LedgerGroup? ParentGroup { get; set; }

//        // Indicates if this group affects gross profit (P&L) or Balance Sheet
//        //public bool IsProfitAndLossGroup { get; set; }

//        // For display ordering
//        //public int DisplayOrder { get; set; }
//        public bool IsActive { get; set; } = true;
//        public Guid EntryBy {  get; set; }
//        public DateTime CreatedAt { get; set; }=DateTime.Now;
//        // Navigation property for child groups
//        public ICollection<LedgerGroup> SubGroups { get; set; }

//        // Navigation property for ledgers under this group
//        [JsonIgnore]
//        public ICollection<Ledger> Ledgers { get; set; }
//    }

//}
