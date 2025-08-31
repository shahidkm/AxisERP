namespace AxisERP.Models
{
    public class ManualJournalLine
    {
        public int ManualJournalLineId { get; set; }
        public int ManualJournalId { get; set; }
        public int AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Description { get; set; }

        public ManualJournal ManualJournal { get; set; }
        public Account Account { get; set; }
    }

}
