using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class UserMasterVM
    {
        public long UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ContactNo { get; set; }
        public string ContactEmail { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public bool? UserBlocked { get; set; }
        public DateTime? BolckedDate { get; set; }
        public bool? IsFirstLogin { get; set; }
        public DateTime? PasswordExpiryDate { get; set; }
        public int? LoginAttemptCount { get; set; }
        public bool IsActive { get; set; }
        public string UserPhoto { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool IsPasswordReset { get; set; }
    }
}
