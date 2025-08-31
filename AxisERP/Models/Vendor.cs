namespace AxisERP.Models
{
    public class Vendor
    {
        public int VendorId { get; set; }

        // Basic Info
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        // Business / Legal Info
        public string TRN { get; set; }          // Tax Registration Number
        public string CRNumber { get; set; }     // Commercial Registration
        public string ContactPerson { get; set; }
        public string ContactDesignation { get; set; }

        // Banking / Finance
        public string IBAN { get; set; }
        public string BankName { get; set; }
        public string PaymentTerms { get; set; }
        public string Currency { get; set; }

        // Location
        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Pobox { get; set; }

        // Status
        public bool IsActive { get; set; } = true;

        // Audit
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
