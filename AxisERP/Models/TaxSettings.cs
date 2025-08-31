namespace AxisERP.Models
{

    public class TaxSettings
    {
        public int TaxSettingsId { get; set; }
        public bool EnableTax { get; set; }
        public bool ShowTaxInclusivePrices { get; set; }
        public string DefaultTaxType { get; set; } // GST, VAT, etc.
        public string Country { get; set; }
    }
}
