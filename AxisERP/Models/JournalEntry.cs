namespace AxisERP.Models
{
    public class JournalEntry
    {
        public int JournalEntryId { get; set; }
        public DateTime EntryDate { get; set; }
        public string ReferenceNumber { get; set; }
        public string Description { get; set; }

        public ICollection<JournalEntryLine> Lines { get; set; }
    }
}
