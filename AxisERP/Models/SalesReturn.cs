namespace AxisERP.Models
{
    public class SalesReturn
    {
        public int SalesReturnId { get; set; }
        public int SalesInvoiceId { get; set; }
        public DateTime ReturnDate { get; set; }
        public string Reason { get; set; }

        public ICollection<SalesReturnItem> SalesReturnItems { get; set; }
    }
}
