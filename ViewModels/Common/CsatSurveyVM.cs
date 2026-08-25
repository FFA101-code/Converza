using System;

namespace ViewModels.Common
{
    public class CsatSurveyVM
    {
        public string ConversationUid { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public long CustomerId { get; set; }
    }

    public class CsatSummaryVM
    {
        public double AverageRating { get; set; }
        public int TotalResponses { get; set; }
        public int Rating1Count { get; set; }
        public int Rating2Count { get; set; }
        public int Rating3Count { get; set; }
        public int Rating4Count { get; set; }
        public int Rating5Count { get; set; }
    }

    public class CsatResponseVM
    {
        public long Id { get; set; }
        public long ConversationId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime SubmittedOn { get; set; }
    }
}
