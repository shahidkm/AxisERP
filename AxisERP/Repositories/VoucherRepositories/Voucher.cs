
using AxisERP.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AxisERP.Repositories.VoucherRepositories
{
    public enum VoucherType
    {
        Sales,
        Purchase,
        Payment,
        Receipt,
        Journal,
        Contra,
        Payroll
    }
    public class Voucher
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public VoucherType Type { get; set; }
        public DateTime Date { get; set; }
        public string Narration { get; set; } = string.Empty;

        // Navigation
        public ICollection<VoucherEntry> Entries { get; set; } = new List<VoucherEntry>();
        public ICollection<VoucherItem>? Items { get; set; } // Optional for stock-based vouchers
        public DispatchDetails? DispatchDetails { get; set; }
    }


    public class VoucherEntry
    {
        public int Id { get; set; }
        public int VoucherId { get; set; }
        [JsonIgnore]
        public Voucher Voucher { get; set; }

        public int LedgerId { get; set; }
        public Ledger Ledger { get; set; }

        public decimal Amount { get; set; }
        public EntryType EntryType { get; set; } // Debit or Credit
    }

    public enum EntryType
    {
        Debit,
        Credit
    }
    public class VoucherItem
    {
        public int Id { get; set; }
        public int VoucherId { get; set; }
        public Voucher Voucher { get; set; }

        public int ItemId { get; set; }
        public StockItem Item { get; set; }

        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Total => Quantity * Rate;

        public GSTTaxDetail? GSTTaxDetail { get; set; }
    }

    public class GSTTaxDetail
    {
        public int Id { get; set; }
        public int VoucherItemId { get; set; }
        public VoucherItem VoucherItem { get; set; }

        public decimal CGSTPercent { get; set; }
        public decimal SGSTPercent { get; set; }
        public decimal IGSTPercent { get; set; }

        public decimal CGSTAmount => (VoucherItem.Total * CGSTPercent) / 100;
        public decimal SGSTAmount => (VoucherItem.Total * SGSTPercent) / 100;
        public decimal IGSTAmount => (VoucherItem.Total * IGSTPercent) / 100;
    }

    public class DispatchDetails
    {
        public int Id { get; set; }
        public int VoucherId { get; set; }
        public Voucher Voucher { get; set; }

        public string DeliveryNoteNumber { get; set; }
        public DateTime? DispatchDate { get; set; }
        public string DispatchedThrough { get; set; } // e.g., Transport Name
        public string Destination { get; set; }
        public string LRNumber { get; set; } // Lorry Receipt No.
        public string VehicleNumber { get; set; }

        public decimal FreightCharges { get; set; }
    }

    public class StockItem
    {
        [Key]
        public int ItemId { get; set; }

        public int CompanyId { get; set; }

        public string ItemName { get; set; }

        public int? GroupId { get; set; }

        public int? CategoryId { get; set; }

        public int? UnitId { get; set; }
        public int? GodownId { get; set; }

        public decimal? OpeningQty { get; set; }

        public decimal? OpeningRate { get; set; }
        public string? IsGstApplicable { get; set; }
        public string? HsnSacCode { get; set; }
        public string? GstRate { get; set; }
        public string? TypeOfSupply { get; set; }
        public decimal? OpeningValue => OpeningQty * OpeningRate;

        public decimal? Quantity { get; set; }  // ✅ Add this property to hold current quantity

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public StockGroup Group { get; set; }

        public StockCategory Category { get; set; }

        public UnitOfMeasure Unit { get; set; }
        public Godown Godown { get; set; }
    }
    public class StockGroup
    {
        [Key]
        public int StockGroupId { get; set; }
        public int CompanyId { get; set; }
        public string GroupName { get; set; }
        public string? Alias { get; set; }
        public int? ParentGroupId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        //public Company Company { get; set; }
        public StockGroup? ParentGroup { get; set; }
        //public ICollection<StockGroup> SubGroups { get; set; }
        //public ICollection<StockItem> StockItems { get; set; }
    }

    public class StockCategory
    {
        public int StockCategoryId { get; set; }
        public int CompanyId { get; set; }
        public string CategoryName { get; set; }
        public string? Alias { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;


        //public ICollection<StockItem> StockItems { get; set; }
    }

    public class UnitOfMeasure
    {
        [Key]
        public int UnitId { get; set; }
        public int CompanyId { get; set; }
        public string UnitName { get; set; }
        public string Symbol { get; set; }
        public string QuantityCode { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;


        //public ICollection<StockItem> StockItems { get; set; }
    }

    public class Godown
    {
        [Key]
        public int GodownId { get; set; }
        public int CompanyId { get; set; }
        public string GodownName { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        //public Company Company { get; set; }
        //public ICollection<StockTransaction> StockTransactions { get; set; }
    }

}
