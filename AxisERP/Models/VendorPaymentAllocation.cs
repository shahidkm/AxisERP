namespace AxisERP.Models
{
    public class VendorPaymentAllocation
    {
        public int VendorPaymentAllocationId { get; set; }
        public int VendorPaymentId { get; set; }
        public int VendorBillId { get; set; }
        public decimal AllocatedAmount { get; set; }

        public VendorPayments VendorPayment { get; set; }
    }
}
