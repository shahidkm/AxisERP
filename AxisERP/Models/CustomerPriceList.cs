namespace AxisERP.Models
{
    public class CustomerPriceList
    {
        public int CustomerPriceListId { get; set; }
        public int CustomerId { get; set; }
        public int PriceListId { get; set; }

        public Customer Customer { get; set; }
        public PriceList PriceList { get; set; }
    }
}
