using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class OrganizationSubscription
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public int PlanId { get; set; }
        public string Status { get; set; }
        public string BillingCycle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? TrialEndsOn { get; set; }
        public bool IsTrialUsed { get; set; }
        public decimal AmountPaid { get; set; }
        public string Currency { get; set; }
        public string PaymentMethod { get; set; }
        public string ExternalSubscriptionId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? CancelledOn { get; set; }
    }
}
