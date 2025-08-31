namespace AxisERP.Models
{
    public class DebitNoteItem
    {
        public int DebitNoteItemId { get; set; }
        public int DebitNoteId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }

        public DebitNote DebitNote { get; set; }
        public Product Product { get; set; }
    }

}
