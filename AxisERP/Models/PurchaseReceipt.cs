namespace AxisERP.Models
{
    public class PurchaseReceipt
    {
        public int PurchaseReceiptId { get; set; }
        public int PurchaseOrderId { get; set; }
        public DateTime ReceiptDate { get; set; }

        public PurchaseOrder PurchaseOrder { get; set; }
        public ICollection<PurchaseReceiptItem> PurchaseReceiptItems { get; set; }
    }
}
