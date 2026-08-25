using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Customers
{
    public class CustomerChatVM
    {
        public long? CustomerId { get; set; }
        public long GroupId { get; set; }
        public long? UserId { get; set; }
        public long? AgentId { get; set; }
        public string Message { get; set; }        
        public string Source { get; set; }
        public string IpAddress { get; set; }
        public string ConversationUId { get; set; }
        public bool IsResolved { get; set; }
        public string ConnectionId { get; set; }       
        public bool IsFromWidget { get; set; }
        public string Channelid { get; set; }
        public string Type { get; set; }
        public string DocumentOrignalname { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string Icon { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string TempChatId { get; set; }
        
        //customer details
        public string Name { get; set; }
        public string ContactNo { get; set; }
        public string Emailaddress { get; set; }
        public string Cnic { get; set; }
        public string Mobiletoken { get; set; }
        public string Timezone { get; set; }
        public string Caption { get; set; } = string.Empty;
        public int CallerAppType { get; set; }
        public int OrganizationId { get; set; }

    }
    public class CustomerChatDetailsVM
    {
        //customer details
        public long? CustomerId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string ContactNo { get; set; }
        public string Cnic { get; set; }
        public string IpAddress { get; set; }
        public DateTime? CreatedDate { get; set; }
        //chat details
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
        public bool IsResolved { get; set; }
        public string ConversationUid { get; set; }
        // public string ConnectionId { get; set; }
        public string Timezone { get; set; }


    }
    public class PrivateChat 
    {
        public long? CustomerId { get; set; }
        public long? AgentId { get; set; }
        public string ConversationUid { get; set; }
        public string Message { get; set; }
        public string ReceiverConnectionId { get; set; }
        //public string AgentConnectionId { get; set; }
        public string ReceiverName { get; set; }
        public bool IsFromWidget { get; set; }
        public string Type { get; set; }
        public long? GroupId { get; set; }
        public string ConversationType { get; set; }
        public string DocumentOrignalname { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string Icon { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }

        public string TempChatId { get; set; }
        public string Timezone { get; set; }
        public string Caption { get; set; } = string.Empty;
        public long ConversationDetailId { get; set; }
    }

}
