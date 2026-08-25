using System;
using System.ComponentModel.DataAnnotations;

namespace ViewModels.Common
{
    public class InvitationVM
    {
        public long Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string RoleName { get; set; } = "Agent";
        public long? UserGroupId { get; set; }
        public string Token { get; set; }
        public long InvitedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ExpiresOn { get; set; }
        public bool IsAccepted { get; set; }
        public string InviterName { get; set; }
        public string OrganizationName { get; set; }
    }

    public class AcceptInvitationVM
    {
        [Required]
        public string Token { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        public string ContactNo { get; set; }
    }
}
