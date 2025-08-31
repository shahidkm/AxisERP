namespace AxisERP.Models
{
    public class ProductBatch
    {
        public int ProductBatchId { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public Product Product { get; set; }
    }

}
