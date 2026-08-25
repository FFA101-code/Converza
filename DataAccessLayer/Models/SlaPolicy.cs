using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class SlaPolicy
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public string Name { get; set; }
        public int FirstResponseMinutes { get; set; }
        public int ResolutionMinutes { get; set; }
        public bool EscalateOnBreach { get; set; }
        public long? EscalateToAgentId { get; set; }
        public long? EscalateToGroupId { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
