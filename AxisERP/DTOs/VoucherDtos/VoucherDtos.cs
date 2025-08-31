namespace AxisERP.DTOs.VoucherDtos
{
    public class CreatePurchaseVoucherDto
    {
        public int VendorId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; }
        public string Narration { get; set; }
        public List<PurchaseVoucherItemDto> Items { get; set; } = new();
    }

    public class PurchaseVoucherItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
    }

    public class UpdatePurchaseVoucherDto : CreatePurchaseVoucherDto
    {
        public int PurchaseVoucherId { get; set; }
    }

    public class GetPurchaseVoucherDto
    {
        public int PurchaseVoucherId { get; set; }
        public string VoucherNumber { get; set; }
        public DateTime Date { get; set; }
        public string VendorName { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class CreateSalesVoucherDto
    {
        public int CustomerId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public decimal Discount { get; set; } // overall discount
        public List<SalesVoucherItemDto> Items { get; set; } = new();
    }

    public class SalesVoucherItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
    }

    public class UpdateSalesVoucherDto : CreateSalesVoucherDto
    {
        public int SalesVoucherId { get; set; }
    }


    public class GetSalesVoucherDto
    {
        public int SalesVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal NetAmount { get; set; }
    }

    public class CreatePaymentVoucherDto
    {
        public int PaidToLedgerId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string PaymentMode { get; set; } = string.Empty; // Cash, Bank, UPI, etc.
        public decimal Amount { get; set; }
        public string Narration { get; set; } = string.Empty;
    }


    public class GetPaymentVoucherDto
    {
        public int PaymentVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string PaidToLedgerName { get; set; } = string.Empty;
        public string PaymentMode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class CreateReceiptVoucherDto
    {
        public int ReceivedFromLedgerId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string ReceiptMode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Narration { get; set; } = string.Empty;
    }

    public class UpdateReceiptVoucherDto : CreateReceiptVoucherDto
    {
        public int ReceiptVoucherId { get; set; }
    }

    public class GetReceiptVoucherDto
    {
        public int ReceiptVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string ReceivedFromLedgerName { get; set; } = string.Empty;
        public string ReceiptMode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
    public class CreateContraVoucherDto
    {
        public int FromLedgerId { get; set; } // e.g., Cash/Bank A
        public int ToLedgerId { get; set; }   // e.g., Bank B
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Narration { get; set; } = string.Empty;
    }

    public class UpdateContraVoucherDto : CreateContraVoucherDto
    {
        public int ContraVoucherId { get; set; }
    }

    public class GetContraVoucherDto
    {
        public int ContraVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string FromLedgerName { get; set; } = string.Empty;
        public string ToLedgerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class CreateJournalVoucherDto
    {
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public List<JournalEntryDto> Entries { get; set; } = new(); // at least 2 entries
    }

    public class JournalEntryDto
    {
        public int LedgerId { get; set; }
        public decimal Debit { get; set; }  // 0 if not used
        public decimal Credit { get; set; } // 0 if not used
    }
    public class UpdateJournalVoucherDto : CreateJournalVoucherDto
    {
        public int JournalVoucherId { get; set; }
    }

    public class GetJournalVoucherDto
    {
        public int JournalVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Narration { get; set; } = string.Empty;
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
    }

    public class CreatePurchaseReturnVoucherDto
    {
        public int VendorId { get; set; }
        public int? OriginalPurchaseVoucherId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public List<PurchaseReturnVoucherItemDto> Items { get; set; } = new();
    }

    public class PurchaseReturnVoucherItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
    }

    public class UpdatePurchaseReturnVoucherDto : CreatePurchaseReturnVoucherDto
    {
        public int PurchaseReturnVoucherId { get; set; }
    }

    public class GetPurchaseReturnVoucherDto
    {
        public int PurchaseReturnVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }
    public class CreateSalesReturnVoucherDto
    {
        public int CustomerId { get; set; }
        public int? OriginalSalesVoucherId { get; set; }
        public DateTime Date { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public List<SalesReturnVoucherItemDto> Items { get; set; } = new();
    }

    public class SalesReturnVoucherItemDto
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
    }

    public class UpdateSalesReturnVoucherDto : CreateSalesReturnVoucherDto
    {
        public int SalesReturnVoucherId { get; set; }
    }

    public class GetSalesReturnVoucherDto
    {
        public int SalesReturnVoucherId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }

    public class UpdatePaymentVoucherDto : CreatePaymentVoucherDto
    {
        public int PaymentVoucherId { get; set; }
    }

}
