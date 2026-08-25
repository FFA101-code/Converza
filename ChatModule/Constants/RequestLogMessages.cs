using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class RequestLogMessages
    {
        public static string NewChat = "NewChat";
        public static string BulkNewChat = "BulkNewChat";
        public static string Sender = "Sender";
        public static string NotificationSentAgainstConnectionIds = "Notification sent against connection ids";
        public static string NotificationListner = "Notification listener";
        public static string NewChatReceiver = "NewChatReceiver";
        public static string UnseenConversationList = "unSeenConversationlist";
        public static string SendPrivateMessage = "SendPrivateMessage";
        public static string BulkSendPrivateMessage = "BulkSendPrivateMessage";
        public static string AgentId = " Agent Id ";
        public static string CustomerId = " customer Id ";
        public static string ListenersReceive = "Listeners.Receive";
        public static string CustomerJoinedFromWidget = "CustomerJoinedFromWidget";
        public static string CustomerJoinedFromMobile = "CustomerJoinedFromMobile";
        public static string HeartBeat = "Heartbeat function called";
        public static string IndicateTyping = "IndicateTyping";
        public static string IndicateTypingCustomerConnectionId = "IndicateTyping-_customer connectionId";
        public static string ReadReceipt = "ReadReceipt";
        public static string AssignChat = "AssignChat";
        public static string VerifyConversation = "VerifyConversation";
        public static string UpdateConversationStatus = "UpdateConversationStatus";
        public static string SaveMessage = "SaveMessage";
        public static string ConversationUid = " conversationUid ";
        public static string AgentJoinedConversation = "Agent joined conversation";
        public static string OnDisconnectedAsync = "OnDisconnectedAsync";
        public static string FcmSendResponse = "FcmSendResponse";
        public static string FcmNotification = "FcmNotification";
        public static string Fcmconfiguration = "Fcmconfiguration";
        public static string UploadFileAsyncAWS = "UploadFileAsyncAWS";
        public static string UpdateUser1 = "UpdateUser1";
        public static string UpdateUser2 = "UpdateUser2";
        public static string SendFcmNotificationsAgent = "SendFcmNotificationsAgent";
        public static string SendFcmNotificationsCustomer = "SendFcmNotificationsCustomer";
        public static string StandardAgentJoined = "StandardAgentJoined";
        public static string ConnectionIdAgainstUserId = "ConnectionId against UserId";
        public static string AddAdminConnectionToGroup = "Add admin connection to group";
        public static string CutomerJoinedFromWidget = "CutomerJoinedFromWidget";
        public static string ConnectionInfo = "ConnectionInfo";

        public static string NotificationSentToGroup = @"Notification listener called to the group: {0}";
        public static string NotificationSentToConnectionIds = @"Notification listener called to connection ids: {0}";
        public static string ReceiveMessageSentToGroup = @"ReceiveMessage listener called to the group: {0}";

        public static string UserIdConnectionIdMapping = @"UserId: {1}, ConnectionId: {0}";
        public static string GroupNameConnectionIdMapping = @"Group Name: {0}, Connection Id: {1}";
        public static string GroupNameCustomerConnectionIdMapping = @"Group Name: {0}, Customer Connection Id: {1}";

    }
}
