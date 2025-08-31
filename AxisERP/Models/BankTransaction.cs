namespace AxisERP.Models
{
    public class BankTransaction
    {
        public int BankTransactionId { get; set; }
        public int BankAccountId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Reference { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // Deposit, Withdrawal
        public string Description { get; set; }

        public BankAccount BankAccount { get; set; }
    }
}
