using System.ComponentModel.DataAnnotations;

namespace ViewModels.Common
{
    public class SmtpConfigurationVM
    {
        public int Id { get; set; }
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; } = 587;
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
        public bool UseSsl { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }

    public class SmtpTestVM
    {
        [Required]
        [EmailAddress]
        public string TestEmail { get; set; }
    }
}
