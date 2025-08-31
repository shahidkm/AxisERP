namespace AxisERP.Models
{
    public class BinStock
    {
        public int BinStockId { get; set; }
        public int WarehouseBinId { get; set; }
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public decimal Quantity { get; set; }

        public WarehouseBin WarehouseBin { get; set; }
        public Product Product { get; set; }
        public ProductVariant Variant { get; set; }
    }
}
