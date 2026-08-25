using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Conversation
    {
        public long Conversationid { get; set; }
        public long? Agentid { get; set; }
        public long? Groupid { get; set; }
        public long? Customerid { get; set; }
        public string Conversationuid { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public string Source { get; set; }
        public long? Forwardedto { get; set; }
        public bool Isagentreplied { get; set; }
        public int Replycount { get; set; }
        public string Browserversion { get; set; }
        public string Os { get; set; }
        public string Browser { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string ConversationType { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public int Status { get; set; }
        public bool? IsResolved { get; set; }
        public string Timezone { get; set; }
        public bool? IsSeen { get; set; }
        public string Caption { get; set; }
        public int Organizationid { get; set; }
    }
}
