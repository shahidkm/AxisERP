namespace AxisERP.Models
{
    public class CustomerGroup
    {
        public int CustomerGroupId { get; set; }

        // Core Info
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
        public string? Notes { get; set; }

        // Audit Columns
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; } = "System";
        public string? ModifiedBy { get; set; }

        // Navigation
        public ICollection<CustomerGroupMember>? CustomerGroupMembers { get; set; } = new List<CustomerGroupMember>();
    }
}
