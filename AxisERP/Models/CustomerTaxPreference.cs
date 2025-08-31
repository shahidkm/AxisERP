namespace AxisERP.Models
{
    public class CustomerTaxPreference
    {
        public int CustomerTaxPreferenceId { get; set; }
        public int CustomerId { get; set; }
        public int? TaxId { get; set; }
        public int? TaxGroupId { get; set; }
        public string PreferenceType { get; set; } // Exempted, Standard, etc.
    }
}
