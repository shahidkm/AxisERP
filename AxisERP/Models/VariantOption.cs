namespace AxisERP.Models
{
    public class VariantOption
    {
        public int VariantOptionId { get; set; }
        public int ProductVariantId { get; set; }
        public string OptionValue { get; set; }

        public ProductVariant ProductVariant { get; set; }
    }
}
