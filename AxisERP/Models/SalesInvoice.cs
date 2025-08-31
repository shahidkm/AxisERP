namespace AxisERP.Models
{
    public class SalesInvoice
    {
        public int SalesInvoiceId { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        public ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; }
    }
}
