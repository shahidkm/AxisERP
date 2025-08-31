namespace AxisERP.Models
{
    public class OpeningBalance
    {
        public int OpeningBalanceId { get; set; }
        public DateTime AsOfDate { get; set; }
        public string Notes { get; set; }
        public ICollection<OpeningBalanceLine> Lines { get; set; }
    }
}
