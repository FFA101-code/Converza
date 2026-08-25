using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class OnboardingStatus
    {
        public int Id { get; set; }
        public int Organizationid { get; set; }
        public bool HasCustomizedWidget { get; set; }
        public bool HasConnectedChannel { get; set; }
        public bool HasInvitedAgent { get; set; }
        public bool HasCreatedGroup { get; set; }
        public bool HasSetBusinessHours { get; set; }
        public bool IsOnboardingComplete { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? CompletedOn { get; set; }
    }
}
