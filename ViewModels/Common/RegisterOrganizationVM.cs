using System.ComponentModel.DataAnnotations;

namespace ViewModels.Common
{
    public class RegisterOrganizationVM
    {
        [Required]
        public string OrgName { get; set; }

        [Required]
        public string Timezone { get; set; }

        [Required]
        public string AdminFirstName { get; set; }

        [Required]
        public string AdminLastName { get; set; }

        [Required]
        [EmailAddress]
        public string AdminEmail { get; set; }

        [Required]
        [MinLength(6)]
        public string AdminPassword { get; set; }

        public string Phone { get; set; }
    }
}
