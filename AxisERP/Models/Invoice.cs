using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace AxisERP.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        [Required]
        public string InvoiceType { get; set; } // "Sale", "Purchase", "SalesReturn", "PurchaseReturn"

        [Required]
        public DateTime InvoiceDate { get; set; }

        public int? VendorId { get; set; }
        public int? CustomerId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SalesOrderId { get; set; }

        [Required]
        public decimal Subtotal { get; set; }

        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }

        [Required]
        [Precision(18, 4)]
        public decimal TotalAmount { get; set; }

        public string PaymentStatus { get; set; } = "Unpaid"; // Or "Paid", "Partial", "Overdue"

        public string? ReferenceNumber { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Vendor? Vendor { get; set; }
        public Customer? Customer { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public SalesOrder? SalesOrder { get; set; }

        public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    }
}
