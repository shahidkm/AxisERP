namespace AxisERP.Models
{
    public class ManualJournal
    {
        public int ManualJournalId { get; set; }
        public DateTime JournalDate { get; set; }
        public string Notes { get; set; }
        public ICollection<ManualJournalLine> Lines { get; set; }
    }
}
