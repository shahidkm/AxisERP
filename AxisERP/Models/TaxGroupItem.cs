namespace AxisERP.Models
{
    public class TaxGroupItem
    {
        public int TaxGroupItemId { get; set; }
        public int TaxGroupId { get; set; }
        public int TaxId { get; set; }

        public TaxGroup TaxGroup { get; set; }
        public Tax Tax { get; set; }
    }

}
