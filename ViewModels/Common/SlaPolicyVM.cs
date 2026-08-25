using System;
using System.Collections.Generic;

namespace ViewModels.Common
{
    public class SlaPolicyVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int FirstResponseMinutes { get; set; }
        public int ResolutionMinutes { get; set; }
        public bool EscalateOnBreach { get; set; }
        public long? EscalateToAgentId { get; set; }
        public string EscalateToAgentName { get; set; }
        public long? EscalateToGroupId { get; set; }
        public string EscalateToGroupName { get; set; }
        public bool IsActive { get; set; }
    }

    public class SlaBreachLogVM
    {
        public long Id { get; set; }
        public long ConversationId { get; set; }
        public string ConversationUid { get; set; }
        public string PolicyName { get; set; }
        public string BreachType { get; set; }
        public DateTime BreachedOn { get; set; }
        public bool IsEscalated { get; set; }
        public string EscalatedToAgentName { get; set; }
    }

    public class SlaSummaryVM
    {
        public int TotalConversations { get; set; }
        public int WithinSla { get; set; }
        public int Breached { get; set; }
        public double CompliancePercentage { get; set; }
        public int AvgFirstResponseMinutes { get; set; }
        public int AvgResolutionMinutes { get; set; }
    }
}
