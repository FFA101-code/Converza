using System;
using System.Collections.Generic;

namespace ViewModels.Common
{
    public class SubscriptionPlanVM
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

    public class OrganizationSubscriptionVM
    {
        public long Id { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string Status { get; set; }
        public string BillingCycle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? TrialEndsOn { get; set; }
        public bool IsTrialUsed { get; set; }
        public decimal AmountPaid { get; set; }
        public string Currency { get; set; }
    }

    public class BillingHistoryVM
    {
        public long Id { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime BillingDate { get; set; }
        public DateTime? PaidOn { get; set; }
        public string PaymentMethod { get; set; }
    }

    public class UsageSummaryVM
    {
        public string PlanName { get; set; }
        public int MaxAgents { get; set; }
        public int CurrentAgents { get; set; }
        public int MaxConversationsPerMonth { get; set; }
        public int CurrentMonthConversations { get; set; }
        public DateTime? TrialEndsOn { get; set; }
        public DateTime? SubscriptionEndsOn { get; set; }
        public string Status { get; set; }
        public List<string> AvailableFeatures { get; set; }
    }

    public class SubscribeRequestVM
    {
        public int PlanId { get; set; }
        public string BillingCycle { get; set; }
        public string PaymentMethod { get; set; }
        public string ExternalPaymentId { get; set; }
    }
}
