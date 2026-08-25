using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal MonthlyPrice { get; set; }
        public decimal AnnualPrice { get; set; }
        public int MaxAgents { get; set; }
        public int MaxConversationsPerMonth { get; set; }
        public bool HasFacebookIntegration { get; set; }
        public bool HasWhatsAppIntegration { get; set; }
        public bool HasCsat { get; set; }
        public bool HasAutoAssignment { get; set; }
        public bool HasKnowledgeBase { get; set; }
        public bool HasSla { get; set; }
        public bool HasAnalytics { get; set; }
        public bool HasAuditLogs { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
