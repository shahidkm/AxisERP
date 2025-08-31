namespace AxisERP.Models
{
    public class VendorPayments
    {
        public int VendorPaymentId { get; set; }
        public int SupplierId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }

        public ICollection<VendorPaymentAllocation> VendorPaymentAllocations { get; set; }
    }
}
