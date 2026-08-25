#nullable disable

namespace DataAccessLayer.Models
{
    public class SmtpConfiguration
    {
        public int Id { get; set; }
        public int Organizationid { get; set; }
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
        public bool UseSsl { get; set; }
        public bool IsActive { get; set; }
    }
}
