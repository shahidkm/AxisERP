namespace AxisERP.Models
{

    public class BatchInventory
    {
        public int BatchInventoryId { get; set; }
        public int ProductBatchId { get; set; }
        public int Quantity { get; set; }
        public int WarehouseId { get; set; }

        public ProductBatch ProductBatch { get; set; }
        public Warehouse Warehouse { get; set; }
    }
}
