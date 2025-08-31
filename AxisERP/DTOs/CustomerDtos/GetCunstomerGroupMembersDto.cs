namespace AxisERP.DTOs.CustomerDtos
{
    public class GetCunstomerGroupMembersDto
    {
        public int CustomerGroupMemberId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerGroupName { get; set; }
        public string Role { get; set; } = "Member";
        public bool IsActive { get; set; } = true;
    }
}
