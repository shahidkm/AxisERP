namespace AxisERP.Models
{
    public class VendorRefund
    {
        public int VendorRefundId { get; set; }
        public int SupplierId { get; set; }
        public DateTime RefundDate { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string RefundMode { get; set; }
    }
}
