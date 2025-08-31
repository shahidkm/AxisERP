namespace AxisERP.Models
{
    public class Warehouse
    {
        public int WarehouseId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool IsMainWarehouse { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public ICollection<ProductWarehouse> ProductWarehouses { get; set; }
        public ICollection<WarehouseBin> Bins { get; set; }
        public ICollection<BinStock> BinStocks { get; set; }
    }

}
