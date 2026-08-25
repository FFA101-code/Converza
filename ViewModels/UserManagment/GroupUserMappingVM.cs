using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class GroupUserMappingVM
    {
        public long UserId { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public long? RoleId { get; set; }
        public string? RoleName { get; set; }

        public List<groups> groupsList { get; set; }
    }
    public class groups
    {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
    }
}
