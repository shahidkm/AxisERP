namespace AxisERP.Models
{
    public class PaymentsReceived
    {
        public int PaymentsReceivedId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }

        public ICollection<PaymentAllocation> PaymentAllocations { get; set; }
    }
}
