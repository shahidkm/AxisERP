namespace AxisERP.Models
{
    public class LoginHistory
    {
        public int LoginHistoryId { get; set; }
        public int UserId { get; set; }
        public DateTime LoginTime { get; set; }
        public string IPAddress { get; set; }
        public string DeviceInfo { get; set; }

        public User User { get; set; }
    }
}
