using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{

    public class QueueConversationVM
    {
        public List<ConversationVM> ListConversationVM { get; set; }
    }
    public class ConversationVM
    {
        public long Id { get; set; }
        public long? ToUserId { get; set; } = 0;
        public long? FromUserId { get; set; } = 0;
        public long? GroupId { get; set; } = 0;
        public string GroupName { get; set; } = "";
        public string Sender { get; set; } = "";
        public string Content { get; set; } = "";
        public string Type { get; set; } = "";
        public long? ForwardedTo { get; set; } = 0;
        public long CustomerId  { get; set; } 
        public string CustomerName { get; set; } = "";
        public long? AgentId { get; set; } = 0;
        public string Receiver { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string ConversationUid { get; set; }
        public bool? IsFromWidget { get; set; } = false;
        public bool IsPrivate { get; set; }        
        public int Tiggerevent { get; set; }
        public string PageId { get; set; } = "";
        public string PageName { get; set; } = "";
        public List<Files> files { get; set; }

        public string TempChatId { get; set; } = "";
        public string ErrorCode { get; set; }

        public string ErrorCodeDescription { get; set; }

        public bool? IsSeen { get; set; }
        public string Caption { get; set; }

        public bool IsRecieved { get; set; } = true;

        public bool SendToCustomer { get; set; } = true;
    }
 
    public class MessageViewModel
    {
        public long? ToUserId { get; set; } = 0;
        public long? FromUserId { get; set; } = 0;
        public long? GroupId { get; set; } = 0;
        public long ConversationId { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public string CustomerName { get; set; } = "";
        public string Sender { get; set; } = "";
        public string Receiver { get; set; } = "";
        public string Source { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string? ForwardedTo { get; set; } = "";
        public string ConversationUid { get; set; }
        public int ChildConversationCount { get; set; }
        public string CustomerConnectionId { get; set; }
        public bool IsAgentReplied { get; set; }
        public long CustomerId { get; set; }
        public string CustomerEmail { get; set; } = "";
        public string ConversationType { get; set; } = "";
        public string PageId { get; set; } = "";
        public string PageName { get; set; } = "";
        public List<Files> files { get; set; }
        public string ErrorCode { get; set; }
        public int Status { get; set; }
        public bool? IsResolved { get; set; } = false;
        public bool? IsSeen { get; set; }
        public int Count { get; set; }
        public string Caption { get; set; }

        public string TempChatId { get; set; } = "";
    }

    public class Files 
    {
        public string DocumentName { get; set; } = "";
        public string URL{ get; set; } = "";
        public string Type { get; set; } = "";
        public string Icon { get; set; } = "";

    }

    
}
