namespace AxisERP.DTOs.SaleDtos
{
    public class CreateSaleDto
    {
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? Note { get; set; }
        public List<SaleItemDto> Items { get; set; }
    }
}
