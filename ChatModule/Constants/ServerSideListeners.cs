using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class ServerSideListeners
    {
        public static string CustomerJoinedFromWidget = "CutomerJoinedFromWidget"; // When customer joins from the widget
        public static string CustomerJoinedFromMobile = "CutomerJoinedFromMobile"; // When customer joins from the mobile
        public static string NewChat = "NewChat"; // Called by widget and customer apps on every messages
        public static string SendPrivateMessage = "SendPrivateMessage"; // Called by widget and admin to send messages
        public static string AgentJoined = "AgentJoined"; 
        public static string SyncMessages = "SyncMessages"; // To sync messages
        public static string IndicateTyping = "IndicateTyping"; // To indicate typing messages
        public static string ReadReceipt = "ReadReceipt"; // To communicate read receipt
        public static string AssignChat = "AssignChat";
        public static string IsConversationAlreadyAssigned = "IsConversationAlreadyAssigned";
        public static string AssignedChatListener = "AssignedChatListener";
        public static string UpdateConversationDetails = "UpdateConversationDetails";
        public static string NotificationListener = "NotificationListener";
        public static string UpdateConversationStatus = "UpdateConversationStatus";

    }
}
