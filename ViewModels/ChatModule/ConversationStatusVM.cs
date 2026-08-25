using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class ConversationStatusVM
    {
        public long CustomerId { get; set; }
        public string AgentName { get; set; } 
        public string ConversationUid { get; set; }
        public string NotifyMessage { get; set; }
        public DateTime Timestamp { get; set; }
        public bool? IsResolved { get; set; }
        public long ConversationId { get; set; }
        public string TempChatId { get; set; }
    }
}
