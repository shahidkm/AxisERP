namespace AxisERP.Models
{

    public class TDSTransaction
    {
        public int TDSTransactionId { get; set; }
        public int VendorId { get; set; }
        public int TDSRateId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DeductedOn { get; set; }
        public string ReferenceType { get; set; } // Invoice, Bill, etc.
        public int ReferenceId { get; set; }
    }
}
