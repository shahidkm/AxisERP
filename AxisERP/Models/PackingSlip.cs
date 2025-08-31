namespace AxisERP.Models
{
    public class PackingSlip
    {
        public int PackingSlipId { get; set; }
        public int SalesOrderId { get; set; }
        public DateTime PackedDate { get; set; }
        public string PackedBy { get; set; }

        public ICollection<PackingSlipItem> PackingSlipItems { get; set; }
    }
}
