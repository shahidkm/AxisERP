namespace AxisERP.Models
{
    public class Lead
    {
        public int LeadId { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        public ICollection<FollowUp> FollowUps { get; set; }
    }
}
