namespace AxisERP.Models
{
    public class PurchaseReturnVoucherItem
    {
        public int Id { get; set; }
        public int PurchaseReturnVoucherId { get; set; }
        public PurchaseReturnVoucher PurchaseReturnVoucher { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
    }
}