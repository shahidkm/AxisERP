namespace AxisERP.Models
{
    public class CreditNote
    {
        public int CreditNoteId { get; set; }
        public int CustomerId { get; set; }
        public DateTime DateIssued { get; set; }
        public decimal TotalAmount { get; set; }
        public string Reason { get; set; }

        public ICollection<CreditNoteItem> CreditNoteItems { get; set; }
    }
}
