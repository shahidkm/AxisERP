namespace AxisERP.Models
{
    public class OpeningBalanceLine
    {
        public int OpeningBalanceLineId { get; set; }
        public int OpeningBalanceId { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }

        public OpeningBalance OpeningBalance { get; set; }
        public Account Account { get; set; }
    }

}
