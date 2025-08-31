namespace AxisERP.Models
{
    public class Unit
    {
        public int UnitId { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; } // e.g. kg, pcs, ltr
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string EntryBy { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
