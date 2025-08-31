namespace AxisERP.Models
{
    public class SalesReturnVoucherItem
    {
        public int Id { get; set; }
        public int SalesReturnVoucherId { get; set; }
        public SalesReturnVoucher SalesReturnVoucher { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
    }
}