namespace AxisERP.Models
{
    public class RecurringInvoice
    {
        public int RecurringInvoiceId { get; set; }
        public int CustomerId { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Notes { get; set; }

        public ICollection<RecurringInvoiceItem> RecurringInvoiceItems { get; set; }
    }
}
