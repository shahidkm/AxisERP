namespace AxisERP.Models
{
    public class CustomerGroupMember
    {
        public int CustomerGroupMemberId { get; set; }
        public int CustomerId { get; set; }
        public int CustomerGroupId { get; set; }
        public string Role { get; set; } = "Member";
        public bool IsActive { get; set; } = true;

        // Navigation
        public Customer Customer { get; set; }
        public CustomerGroup CustomerGroup { get; set; }
    }
}
