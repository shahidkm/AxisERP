using System.Security;

namespace AxisERP.Models
{
    public class RolePermission
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public DateTime GrantedAt { get; set; }

        public Role Role { get; set; }
        public Permission Permission { get; set; }
    }
}
