namespace AxisERP.Models
{
    public class FollowUp
    {
        public int FollowUpId { get; set; }
        public int LeadId { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }

        public Lead Lead { get; set; }
        public User User { get; set; }
    }

}
