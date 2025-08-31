namespace AxisERP.Models
{
    public class Tax
    {
        public int TaxId { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
        public bool IsCompound { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }
}
