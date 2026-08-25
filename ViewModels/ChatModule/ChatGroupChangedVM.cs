using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class ChatGroupChangedVM
    {
        public string NotifyMessage { get; set; }
        public long ConversationId { get; set; }
        public string ConversationUid { get; set; }
        public string TempChatId { get; set; }
        public long ConversationDetailId { get; set; }
        public long GroupId { get; set; }
        public long PreviousGroupId { get; set; }
        public long CustomerId { get; set; }
        public string GroupName { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
