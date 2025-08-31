namespace AxisERP.Models
{
    public class ProductVariant
    {
        public int ProductVariantId { get; set; }
        public int ProductId { get; set; }
        public string VariantName { get; set; }

        public Product Product { get; set; }
        public ICollection<VariantOption> VariantOptions { get; set; }
    }
}
