using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.DTOs.InventoryDtos
{
    public class UpdateLedgerDto
    {
        public int Id { get; set; }

        // Basic Info
        public string Name { get; set; }
        public string Alias { get; set; } // optional short name

        // Group Relationship
        public int LedgerGroupId { get; set; }


        // Opening Balance
        [Precision(18, 4)]
        public decimal? OpeningBalance { get; set; }
        public string? OpeningType { get; set; } // "Dr" or "Cr"

        // Tax Related (for GST/VAT enabled systems)
        public bool IsTaxLedger { get; set; }
        public string? TaxType { get; set; } // GST, VAT, ServiceTax, etc.
        public int? TaxPercentage { get; set; }
        public string? TaxRegistrationNumber { get; set; } // e.g. GSTIN

        // Banking (for bank ledgers)
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? IFSC { get; set; }
        public string? Branch { get; set; }

        // Contact Info (for customers / suppliers)
        public string? ContactPerson { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? GSTIN { get; set; }
        public string? PAN { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }

        // Credit Management (for parties)
        [Precision(18, 4)]
        public decimal? CreditLimit { get; set; }
        public int? CreditDays { get; set; }

        // Control flags
        public bool? IsActive { get; set; }
        public bool? IsSystemLedger { get; set; } // true = predefined (like Cash, Profit & Loss)

        // Audit

        public DateTime? UpdatedDate { get; set; }
    }
}
