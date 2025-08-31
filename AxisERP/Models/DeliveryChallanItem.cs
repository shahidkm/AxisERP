namespace AxisERP.Models
{
    public class DeliveryChallanItem
    {
        public int DeliveryChallanItemId { get; set; }
        public int DeliveryChallanId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        public DeliveryChallan DeliveryChallan { get; set; }
    }
}
