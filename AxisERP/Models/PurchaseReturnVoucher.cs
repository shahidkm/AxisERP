//using System;
//using System.Collections.Generic;

//namespace AxisERP.Models
//{
//    public class PurchaseReturnVoucher
//    {
//        public int Id { get; set; }

//        // Link to Voucher master
//        public int VoucherId { get; set; }
//        public Voucher Voucher { get; set; }
//        public int? OriginalPurchaseVoucherId { get; set; }
//        public DateTime Date { get; set; }
//        public string VoucherNumber { get; set; } = string.Empty;
//        public string Narration { get; set; } = string.Empty;
//        public Guid CreatedBy { get; set; }
//        public Guid ModifiedBy { get; set; }
//        public DateTime ModifiedDate { get; set; }
//        // Core details
//        public int VendorId { get; set; }
//        public Vendor Vendor { get; set; }

//        public string ReturnNumber { get; set; } = string.Empty; // e.g. PR-001
//        public DateTime ReturnDate { get; set; }

//        public string Reason { get; set; } = string.Empty; // e.g. Damaged goods
//        public decimal TotalAmount { get; set; }

//        // Return items
//        public ICollection<PurchaseReturnItem> Items { get; set; } = new List<PurchaseReturnItem>();
//    }

//    public class PurchaseReturnItem
//    {
//        public int Id { get; set; }

//        public int PurchaseReturnVoucherId { get; set; }
//        public PurchaseReturnVoucher PurchaseReturnVoucher { get; set; }

//        public int ProductId { get; set; }
//        public Product Product { get; set; }

//        public decimal Quantity { get; set; }
//        public decimal Rate { get; set; }
//        public decimal Amount { get; set; }
//    }
//}
