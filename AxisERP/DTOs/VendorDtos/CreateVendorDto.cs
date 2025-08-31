namespace AxisERP.DTOs.VendorDtos
{
    public class CreateVendorDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public string TRN { get; set; }
        public string CRNumber { get; set; }
        public string ContactPerson { get; set; }
        public string ContactDesignation { get; set; }

        public string IBAN { get; set; }
        public string BankName { get; set; }
        public string PaymentTerms { get; set; }
        public string Currency { get; set; }

        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Pobox { get; set; }
    }

    public class GetVendorDto
    {
        public int VendorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public string TRN { get; set; }
        public string CRNumber { get; set; }
        public string ContactPerson { get; set; }
        public string ContactDesignation { get; set; }

        public string IBAN { get; set; }
        public string BankName { get; set; }
        public string PaymentTerms { get; set; }
        public string Currency { get; set; }

        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Pobox { get; set; }

        public bool IsActive { get; set; }
    }

    public class UpdateVendorDto : CreateVendorDto
    {
        public int VendorId { get; set; }
        public bool IsActive { get; set; }
    }
}
