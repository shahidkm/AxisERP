namespace AxisERP.Models
{

    public class PaymentAllocation
    {
        public int PaymentAllocationId { get; set; }
        public int PaymentsReceivedId { get; set; }
        public int InvoiceId { get; set; }
        public decimal AllocatedAmount { get; set; }

        public PaymentsReceived PaymentsReceived { get; set; }
    }
}
