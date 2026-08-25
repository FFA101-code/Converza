 using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class EngageListener
    {
        public long UserId { get; set; }
        public string AgentName { get; set; }
        public long CustomerId { get; set; }
        public string ConversationUId { get; set; }
    }
    public class AssignedConversationNotify
    {
        public long ConversationId { get; set; }
        public long CustomerId { get; set; }
        public string ConversationUId { get; set; }
        public long GroupId { get; set; } 
        public long? PreviousGroupId { get; set; }
        public string GroupName { get; set; }
        public string AgentName { get; set; }
        public string NotifyMessage { get; set; }
        public DateTime Timestamp { get; set; }
        public long AgentId { get; set; }

    }
    public class SuperAdminConnection
    {
        public long AdminId { get; set; }
        public string AdminConnectionId { get; set; }
        public string AdminMobileConnectionId { get; set; }
        public int OrganizationId { get; set; }
    }
    public class GroupAdminConnection
    {
        public List<long> GroupIdList { get; set; }
        public long GroupAdminId { get; set; }
        public string GroupAdminConnectionId { get; set; }
        public string GroupAdminMobileConnectionId { get; set; }
        public int OrganizationId { get; set; }
    }
}
