using System.Numerics;

namespace AxisERP.Models
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        public int VendorId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public ICollection<PurchaseOrderItem> Items { get; set; }
        public Vendor Vendor { get; set; }
    }
}
