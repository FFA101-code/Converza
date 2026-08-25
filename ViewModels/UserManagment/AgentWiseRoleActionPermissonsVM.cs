using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class AgentWiseRoleActionPermissonsVM
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; }
        public List<Permissions> ListPermissions { get; set; }
    }

    public class Permissions
    {
        public long ActionId { get; set; }
        public int? AccessLevelCode { get; set; }
        public string AccessLevel { get; set; }
    }
}
