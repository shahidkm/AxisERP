namespace AxisERP.Models
{
    public class CustomerRefund
    {
        public int CustomerRefundId { get; set; }
        public int CustomerId { get; set; }
        public DateTime RefundDate { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string RefundMode { get; set; }
    }
}
