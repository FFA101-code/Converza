using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class CsatSurvey
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public long ConversationId { get; set; }
        public long CustomerId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime SubmittedOn { get; set; }
    }
}
