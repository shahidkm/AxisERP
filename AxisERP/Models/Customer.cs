namespace AxisERP.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        // Basic Info
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        // Gulf-Specific Legal/Tax Info
        public string? TRN { get; set; } // Tax Registration Number (UAE/KSA VAT)
        public string? CRNumber { get; set; } // Commercial Registration (Saudi / Qatar)
        public string? CivilId { get; set; } // Kuwait / Oman National Civil ID
        public string? PassportNumber { get; set; } // For expat customers
        public string? Nationality { get; set; } // Expat/GCC national

        // Business Details
        public string? CompanyName { get; set; }
        public string? Industry { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactDesignation { get; set; }

        // Financial Info
        public string? IBAN { get; set; }
        public string? BankName { get; set; }
        public string? PaymentTerms { get; set; } = "Net 30";
        public string? Currency { get; set; } = "AED"; // Default to AED, but could be SAR, QAR, OMR, BHD, KWD

        // Location Info
        public string? Country { get; set; } = "UAE";
        public string? City { get; set; }
        public string? Pobox { get; set; }
        public string? Region { get; set; } // Emirates, Riyadh region, etc.

        // Compliance
        public bool IsVatRegistered { get; set; } = true;
        public DateTime? VatRegistrationDate { get; set; }

        // Status
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public int CreatedBy { get; set; } = 1;
        public int? ModifiedBy { get; set; }

        // Navigation properties
        public ICollection<CustomerContact>? CustomerContacts { get; set; }
        public ICollection<CustomerPriceList>? CustomerPriceLists { get; set; }
        public ICollection<CustomerGroupMember>? CustomerGroupMembers { get; set; }
    }
}
