using System;
using System.ComponentModel.DataAnnotations;

namespace AxisERP.Models
{
    public class Company
    {
        public int CompanyId { get; set; }

        [Required]
        public string UserId { get; set; }

        // Basic Info
        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, StringLength(250)]
        public string Address { get; set; }

        [Required]
        public string Emirate { get; set; } // e.g., Sharjah, Dubai

        [Required]
        public string Country { get; set; }

        [Required]
        public string City { get; set; }

        [Required, StringLength(10, MinimumLength = 3)]
        public string ZipCode { get; set; }

        // Contact
        [Required, Phone]
        public string Phone { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Url]
        public string? Website { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        // UAE-Specific Legal/Trade Info
        [Required]
        public string TradeLicenseNumber { get; set; }

        [Required]
        public DateOnly TradeLicenseExpiry { get; set; }

        public string? ChamberOfCommerceNumber { get; set; }

        public string? VATNumber { get; set; }

        //[Required]
        public bool IsVATRegistered { get; set; }

        // International/Optional Tax Info
        //[RegularExpression(@"^[0-9A-Z]{15}$", ErrorMessage = "Invalid GSTIN format")]
        public string? GSTIN { get; set; }

        //[RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]$", ErrorMessage = "Invalid PAN format")]
        public string? PAN { get; set; }

        // Financial Info
        //[Required]
        public DateOnly FinancialYearFrom { get; set; }

        //[Required]
        public DateOnly BooksBeginFrom { get; set; }

        //[StringLength(3, MinimumLength = 3, ErrorMessage = "Currency code must be 3 characters")]
        public string? BaseCurrency { get; set; } = "AED";

        // Audit & Status
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public string? Image { get; set; }
    }
}
