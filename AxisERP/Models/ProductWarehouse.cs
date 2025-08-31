namespace AxisERP.Models
{
    public class ProductWarehouse
    {
        public int ProductWarehouseId { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public ICollection<Product> Products { get; set; }
        public Warehouse Warehouse { get; set; }
    }
}
