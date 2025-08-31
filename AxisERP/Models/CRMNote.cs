namespace AxisERP.Models
{
    public class CRMNote
    {
        public int CRMNoteId { get; set; }
        public int LeadId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }

        public Lead Lead { get; set; }
    }

}
