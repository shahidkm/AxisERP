namespace AxisERP.Models
{
    public class StockTransferItem
    {
        public int StockTransferItemId { get; set; }
        public int StockTransferId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public StockTransfer StockTransfer { get; set; }
        public Product Product { get; set; }
    }
}
