using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class AuditLog
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string Details { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
