using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class Invitation
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public string RoleName { get; set; }
        public long? UserGroupId { get; set; }
        public long InvitedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ExpiresOn { get; set; }
        public bool IsAccepted { get; set; }
    }
}
