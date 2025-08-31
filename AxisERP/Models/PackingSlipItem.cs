namespace AxisERP.Models
{
    public class PackingSlipItem
    {
        public int PackingSlipItemId { get; set; }
        public int PackingSlipId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        public PackingSlip PackingSlip { get; set; }
    }
}
