namespace AxisERP.Models
{
    public class PurchaseReceiptItem
    {
        public int PurchaseReceiptItemId { get; set; }
        public int PurchaseReceiptId { get; set; }
        public int ProductId { get; set; }
        public int QuantityReceived { get; set; }

        public PurchaseReceipt PurchaseReceipt { get; set; }
        public Product Product { get; set; }
    }

}
