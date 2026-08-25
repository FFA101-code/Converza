using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class ClientSideListeners
    {
        // Following listeners are called from server to communicate to signalR clients including mobile and web
        public static string Receive = "ReceiveMessage"; // To send messages to signalR clients
        public static string Notification = "Notifications"; // To send notifications to signalR clients
        public static string Error = "onError"; //  To send errors to signalR clients
        public static string AssignChat = "AssignChatListener"; // When chat is manually assigned to any agent
        public static string Engage = "EngageListener"; // When chat is engaged by user
        public static string ConversationStatus = "ConversationStatusListener"; // When conversation is resolved or reopened
        public static string NewChatReceiver = "NewChatReceiver"; // Called by mobile only when chat is received
        public static string ReadReceiptListener = "ReadReceiptListener"; // To notify when a message is read
        public static string TypingIndicatorListener = "TypingIndicatorListener"; // to notify when someone is typing
        public static string UnSeenConversationCountListener = "UnSeenConversationCountListener"; // to notify unseen message count
        public static string SyncMessagesListener = "SyncMessagesListener"; // to send the pending messages
        public static string BulkNewChatListener = "BulkNewChatListener"; // to send the pending messages
        public static string BulkSendPrivateMessageListener = "BulkSendPrivateMessageListener";
        public static string ForceLogoutListener = "ForceLogoutListener";
        public static string ChatGroupChangedListener = "ChatGroupChangedListener";
        public static string CsatSurveyListener = "CsatSurveyListener";
    }
}
