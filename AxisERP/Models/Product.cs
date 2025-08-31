namespace AxisERP.Models
{

    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public int CategoryId { get; set; }
        public int UnitId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal Stock { get; set; } = 0;
        public bool IsActive { get; set; }
        //public int? ProductWarehouseId { get; set; }
        public Category Category { get; set; }
        public Unit Unit { get; set; }
  
    }

}
