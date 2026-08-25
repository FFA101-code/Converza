using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class UnSeenConversation
    {
        public List<UnSeenDataModel> unSeenConversationlist { get; set; }
    }

    public class UnSeenDataModel
    {
        public string conversationUId { get; set; }
        public int count { get; set; }
    }

}


