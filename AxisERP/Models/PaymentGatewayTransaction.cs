namespace AxisERP.Models
{
    public class PaymentGatewayTransaction
    {
        public int PaymentGatewayTransactionId { get; set; }
        public int PaymentGatewayId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string ExternalTransactionId { get; set; }
        public string Notes { get; set; }

        public PaymentGateway PaymentGateway { get; set; }
    }

}
