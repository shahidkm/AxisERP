namespace AxisERP.Models
{
    public class SalesOrder
    {
        public int SalesOrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }

        public ICollection<SalesOrderItem> SalesOrderItems { get; set; }
    }
}
