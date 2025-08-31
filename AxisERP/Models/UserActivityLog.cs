namespace AxisERP.Models
{
    public class UserActivityLog
    {
        public int LogId { get; set; }
        public int UserId { get; set; }
        public string Activity { get; set; }
        public string Module { get; set; }
        public DateTime ActionTime { get; set; }

        public User User { get; set; }
    }

}
