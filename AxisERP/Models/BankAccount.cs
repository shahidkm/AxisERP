namespace AxisERP.Models
{
    public class BankAccount
    {
        public int BankAccountId { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string IFSCCode { get; set; }
        public bool IsActive { get; set; }
    }

}
