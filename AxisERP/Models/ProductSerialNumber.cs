namespace AxisERP.Models
{

    public class ProductSerialNumber
    {
        public int ProductSerialNumberId { get; set; }
        public int ProductId { get; set; }
        public string SerialNumber { get; set; }
        public bool IsSold { get; set; }

        public Product Product { get; set; }
    }
}
