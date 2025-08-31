namespace AxisERP.Models
{
    public class DebitNote
    {
        public int DebitNoteId { get; set; }
        public int VendorBillId { get; set; }
        public DateTime NoteDate { get; set; }
        public string Reason { get; set; }

        public VendorBill VendorBill { get; set; }
        public ICollection<DebitNoteItem> DebitNoteItems { get; set; }
    }
}
