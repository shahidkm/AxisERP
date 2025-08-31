namespace AxisERP.Models
{
    public class CreditNoteItem
    {
        public int CreditNoteItemId { get; set; }
        public int CreditNoteId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }

        public CreditNote CreditNote { get; set; }
    }
}
