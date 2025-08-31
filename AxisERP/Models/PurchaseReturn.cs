using System.Numerics;

namespace AxisERP.Models
{
    public class PurchaseReturn
    {
        public int PurchaseReturnId { get; set; }
        public int VendorId { get; set; }
        public DateTime ReturnDate { get; set; }
        public ICollection<PurchaseReturnItem> Items { get; set; }
        public Vendor Vendor { get; set; }
    }
}
