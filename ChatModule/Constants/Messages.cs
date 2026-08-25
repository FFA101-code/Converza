using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class Messages
    {
        // TODO: Move these hardcoded messages from code to messages table

        // Messages sent befrom server to clients

        // Chat received messages
        public static string NewChatReceived = @"New chat received";
        public static string NewChatReceivedInGroup = @"New chat received in group: {0}";

        // Chat engaged / assigned messages
        public static string ChatHasBeenEngaged = @"This chat has been engaged by agent: {0}";
        public static string ChatHasBeenAssignedToGroup = @"This chat has been assigned to group {0}";
        public static string ChatHasBeenAssignedToAgent = @"This chat has been assigned to agent {0}";
        public static string ConversationAlreadyAssignedToGroup = @"This conversation is already assigned to Group: {0}";
        public static string ConversationAlreadyAssignedToAgent = @"This conversation is already assigned to Agent: {0}";

        // Chat status messages
        public static string ChatHasBeenResolvedByAgent = @"This chat has been resolved by Agent {0}";
        public static string ChatHasBeenReOpened = @"This chat has been reopened by Agent {0}";
        public static string ChatHasBeenReOpenedCustomer = @"This chat has been reopened by Customer {0}";

        // Force logout message
        public static string ForceLogout = @"Your account has been accessed from another location. For security reasons, we will now log you out from this session.";

        // FCM Notifications
        public static string NewChatAssigned = "New chat is assigned to you";
        public static string ChatAssignedToAnotherAgent = "This chat has been assigned to another Agent";

      
    }
}
