namespace AxisERP.DTOs.PurchaseDto
{
    public class CreatePurchaseDto
    {
        public int VendorId { get; set; }
        public DateTime OrderDate { get; set; }
        public List<PurchaseItemDto> Items { get; set; }
    }
}
