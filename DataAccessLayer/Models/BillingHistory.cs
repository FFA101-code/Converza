using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class BillingHistory
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public long SubscriptionId { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime BillingDate { get; set; }
        public DateTime? PaidOn { get; set; }
        public string PaymentMethod { get; set; }
        public string ExternalPaymentId { get; set; }
    }
}
