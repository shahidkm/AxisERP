namespace AxisERP.Models
{

    public class VendorBillItem
    {
        public int VendorBillItemId { get; set; }
        public int VendorBillId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public VendorBill VendorBill { get; set; }
        public Product Product { get; set; }
    }

}
