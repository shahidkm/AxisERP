namespace AxisERP.Models
{
    public class StockAdjustmentItem
    {
        public int StockAdjustmentItemId { get; set; }
        public int StockAdjustmentId { get; set; }
        public int ProductId { get; set; }
        public int QuantityChanged { get; set; }
        public string Remarks { get; set; }

        public StockAdjustment StockAdjustment { get; set; }
        public Product Product { get; set; }
    }
}
