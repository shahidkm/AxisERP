namespace AxisERP.DTOs.ProductWarehouseDtos
{
    public class CreateProductWarehouse
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public decimal Quantity { get; set; }
    }
}
