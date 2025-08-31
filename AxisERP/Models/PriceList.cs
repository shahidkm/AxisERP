namespace AxisERP.Models
{

    public class PriceList
    {
        public int PriceListId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<PriceListProduct> PriceListProducts { get; set; }
        public ICollection<CustomerPriceList> CustomerPriceLists { get; set; }
    }
}
