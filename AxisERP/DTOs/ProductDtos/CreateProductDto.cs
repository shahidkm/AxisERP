namespace AxisERP.DTOs.ProductDtos
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public string SKU { get; set; }
        public int CategoryId { get; set; }
        public int UnitId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal Stock { get; set; }
        public bool IsActive { get; set; }

    }
}
