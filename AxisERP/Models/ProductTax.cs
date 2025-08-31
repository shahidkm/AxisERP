namespace AxisERP.Models
{
    public class ProductTax
    {
        public int ProductTaxId { get; set; }
        public int ProductId { get; set; }
        public int TaxGroupId { get; set; }
        public Product Product { get; set; }
        public TaxGroup TaxGroup { get; set; }
    }
}
