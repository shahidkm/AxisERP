//using System;
//using System.Collections.Generic;

//namespace AxisERP.Models
//{
//    public class SalesReturnVoucher
//    {
//        public int Id { get; set; }

//        // Link to Voucher master
//        public int VoucherId { get; set; }
//        public Voucher Voucher { get; set; }
//        public int? OriginalSalesVoucherId { get; set; }
//        public DateTime Date { get; set; }
//        public string VoucherNumber { get; set; } = string.Empty;
//        public string Narration { get; set; } = string.Empty;
//        public Guid CreatedBy { get; set; }
//        public Guid ModifiedBy { get; set; }
//        public DateTime ModifiedDate { get; set; }

//        // Core details
//        public int CustomerId { get; set; }
//        public Customer Customer { get; set; }

//        public string ReturnNumber { get; set; } = string.Empty; // e.g. SR-001
//        public DateTime ReturnDate { get; set; }

//        public string Reason { get; set; } = string.Empty; // e.g. Wrong item
//        public decimal TotalAmount { get; set; }

//        // Return items
//        public ICollection<SalesReturnItem> Items { get; set; } = new List<SalesReturnItem>();
//    }

//    public class SalesReturnItem
//    {
//        public int Id { get; set; }

//        public int SalesReturnVoucherId { get; set; }
//        public SalesReturnVoucher SalesReturnVoucher { get; set; }

//        public int ProductId { get; set; }
//        public Product Product { get; set; }

//        public decimal Quantity { get; set; }
//        public decimal Rate { get; set; }
//        public decimal Amount { get; set; }
//    }
//}
