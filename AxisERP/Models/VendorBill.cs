namespace AxisERP.Models
{
    public class VendorBill
    {
        public int VendorBillId { get; set; }
        public int SupplierId { get; set; }
        public DateTime BillDate { get; set; }
        public decimal TotalAmount { get; set; }

        public Supplier Supplier { get; set; }
        public ICollection<VendorBillItem> VendorBillItems { get; set; }
    }

}
