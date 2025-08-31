namespace AxisERP.DTOs.CustomerDtos
{
    public class CreateCustomerGroupDto
    {
        public string GroupName { get; set; } = "Unnamed Group";
        public string? Description { get; set; } = "Not specified";

        // Categorization
        public string? GroupType { get; set; } = "General";
        public string? Industry { get; set; } = "Not specified";

        // Tracking & Metrics
        public int? MemberCount { get; set; } = 0;
        public decimal? TotalRevenue { get; set; } = 0.0m;
        public decimal? AverageOrderValue { get; set; } = 0.0m;

        // Status & Priority
        public bool? IsActive { get; set; } = true;
        public int? PriorityLevel { get; set; } = 3; // Default Low priority

        // Communication & Marketing
        public string? PreferredCommunicationChannel { get; set; } = "Email";
        public string? Notes { get; set; } = null;

        // Audit Columns
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; } = null;
        public string? CreatedBy { get; set; } = "System";
       
    }
}
