namespace AxisERP.Models
{
    public class SalesQuoteItem
    {
        public int SalesQuoteItemId { get; set; }
        public int SalesQuoteId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public SalesQuote SalesQuote { get; set; }
    }

}
