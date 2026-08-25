using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class ConversationStatus
    {
        public long AgentId { get; set; }       
        public string AgentName { get; set; }
        public string ConversationUid { get; set; }
        public string GroupName { get; set; }
        public int Status { get; set; }
        public long ConversationId { get; set; }
        public int CallerAppType { get; set; }
    }
}
