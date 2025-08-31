namespace AxisERP.Models
{

    public class PriceListProduct
    {
        public int PriceListProductId { get; set; }
        public int PriceListId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }

        public PriceList PriceList { get; set; }
        public Product Product { get; set; }
    }
}
