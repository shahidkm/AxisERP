namespace AxisERP.Models
{
    public class SalesQuote
    {
        public int SalesQuoteId { get; set; }
        public int CustomerId { get; set; }
        public DateTime QuoteDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Notes { get; set; }

        public ICollection<SalesQuoteItem> SalesQuoteItems { get; set; }
    }
}
