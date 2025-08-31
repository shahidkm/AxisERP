namespace AxisERP.Models
{
    public class WarehouseBin
    {
        public int WarehouseBinId { get; set; }
        public int WarehouseId { get; set; }
        public string BinCode { get; set; }
        public string BinName { get; set; }
        public bool IsActive { get; set; } = true;

        public Warehouse Warehouse { get; set; }
        public ICollection<BinStock> BinStocks { get; set; }
    }
}
