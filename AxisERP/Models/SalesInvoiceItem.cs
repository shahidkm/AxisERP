namespace AxisERP.Models
{
    public class SalesInvoiceItem
    {
        public int SalesInvoiceItemId { get; set; }
        public int SalesInvoiceId { get; set; }
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public SalesInvoice SalesInvoice { get; set; }
    }

}
