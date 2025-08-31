namespace AxisERP.Models
{
    public class RecurringInvoiceItem
    {
        public int RecurringInvoiceItemId { get; set; }
        public int RecurringInvoiceId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public RecurringInvoice RecurringInvoice { get; set; }
    }

}
