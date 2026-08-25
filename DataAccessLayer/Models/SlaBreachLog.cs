using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class SlaBreachLog
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public long ConversationId { get; set; }
        public long SlaPolicyId { get; set; }
        public string BreachType { get; set; }
        public DateTime BreachedOn { get; set; }
        public bool IsEscalated { get; set; }
        public long? EscalatedToAgentId { get; set; }
    }
}
