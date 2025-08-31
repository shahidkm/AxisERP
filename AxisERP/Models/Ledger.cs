using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AxisERP.Models
{
    public class InventoryLedger
    {
        [Key]
        public int LedgerId { get; set; }

        public int CompanyId { get; set; }

        public string LedgerName { get; set; }

        public string? Alias { get; set; }

        public int GroupId { get; set; }

        public decimal? OpeningBalance { get; set; }

        public string? DrCr { get; set; }

        public decimal Balance { get; set; }  // ✅ Needed for voucher balance logic

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public InventoryGroup Group { get; set; }
        public BankLedgerDetails? BankDetails { get; set; }
        public GstLedgerDetails? GstDetails { get; set; }
        public BillByBillDetails? BillByBillDetails { get; set; }
    }
    public class InventoryGroup
    {
        [Key]
        public int GroupId { get; set; }
        public int? CompanyId { get; set; }
        public string? GroupName { get; set; }
        public string? Alias { get; set; }
        public int? ParentGroupId { get; set; }
        public string? SubLedger { get; set; }
        public string? NetBalance { get; set; }
        public string? AllocateInPurchase { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public InventoryGroup? ParentGroup { get; set; }
        public ICollection<InventoryGroup> ChildGroups { get; set; } = new List<InventoryGroup>();


        public GroupNature? Nature { get; set; }
    }
    public enum GroupNature
    {
        Asset = 0,
        Liability = 1,
        Income = 2,
        Expense = 3
    }
    public class GstLedgerDetails
    {
        [Key]
        public int LedgerId { get; set; }

        public string GstType { get; set; } // CGST, SGST, IGST
        public decimal GstRate { get; set; }
        public string HsnSacCode { get; set; }

        public InventoryLedger Ledger { get; set; }
    }

    public class BillByBillDetails
    {
        [Key]
        public int LedgerId { get; set; }

        public bool IsBillByBillEnabled { get; set; }
        public int CreditPeriod { get; set; } // in days
        public string? ReferenceType { get; set; } // New Ref, Against Ref, etc.

        public InventoryLedger Ledger { get; set; }
    }
    public class BankLedgerDetails
    {
        [Key]
        public int LedgerId { get; set; }

        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSC { get; set; }
        public string BranchName { get; set; }

        public InventoryLedger Ledger { get; set; }
    }


}
