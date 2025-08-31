namespace AxisERP.Models
{
    public class DeliveryChallan
    {
        public int DeliveryChallanId { get; set; }
        public int SalesOrderId { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string Status { get; set; }

        public ICollection<DeliveryChallanItem> DeliveryChallanItems { get; set; }
    }
}
