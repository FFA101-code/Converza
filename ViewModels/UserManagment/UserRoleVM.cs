using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class UserRoleVM
    {
        public long RoleId { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
