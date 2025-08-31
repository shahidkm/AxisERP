namespace AxisERP.DTOs.CustomerDtos
{
    public class CreateCustomerDto
    {
       
        public int CustomerGroupId { get; set; }   // 🔗 Group linking (optional to update)

        // 📌 Basic Info
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        // 🌍 Gulf-Specific Legal/Tax Info
        public string? TRN { get; set; }
        public string? CRNumber { get; set; }
        public string? CivilId { get; set; }
        public string? PassportNumber { get; set; }
        public string? Nationality { get; set; }

        // 🏢 Business Info
        public string? CompanyName { get; set; }
        public string? Industry { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactDesignation { get; set; }

        // 💰 Financial Info
        public string? IBAN { get; set; }
        public string? BankName { get; set; }
        public string? PaymentTerms { get; set; }
        public string? Currency { get; set; }

        // 📍 Location
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Pobox { get; set; }
        public string? Region { get; set; }

        // ✅ Compliance
        public bool IsVatRegistered { get; set; }
        public DateTime? VatRegistrationDate { get; set; }

        // 🔎 Tracking updates
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
