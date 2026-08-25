using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class LoggedUserVM
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string ProfileImageUrl { get; set; }
        public string Message { get; set; }
        public DateTime PasswordExpiryDate { get; set; }
        public bool IsFirstTimeLogin { get; set; }
        public string Token { get; set; }
        public DateTime ValidTo { get; set; }
        public List<MenuGroupVM> MenuAccess { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool IsPasswordReset { get; set; }
        public AgentWiseRoleActionPermissonsVM AgentRolePermissions { get; set; }
        public int OrganizationId { get; set; }
    }
}
