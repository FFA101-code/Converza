using DataAccessLayer.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Cors;
using ViewModels.Customers;
using Microsoft.AspNetCore.Authorization;
using ChatModule.Common.ChatHub_Helpers;
using DataAccessLayer.CommonFunctions;
using Newtonsoft.Json;
using ChatModule.SignalRHandlers;
using ChatModule.Constants;
using ChatModule.Helpers;
using static DataAccessLayer.CommonFunctions.CommonFunctions;
using ConversationStatus = ChatModule.Common.ChatHub_Helpers.ConversationStatus;

namespace ChatModule.Hubs
{
    
    [Authorize]
    [EnableCors]
    public class ChatHub : Hub
    {
        private readonly converzaContext _context;

        public AgentJoinedHandler agentJoinedHandler;
        public AssignChatHandler assignChatHandler;
        public AssignedChatListenerHandler assingnedChatListenerHandler;
        public CommonHandler commonHandler;
        public CustomerJoinedFromMobileHandler customerJoinedFromMobileHandler;
        public CustomerJoinedFromWidgetHandler customerJoinedFromWidgetHandler;
        public IndicateTypingHandler indicateTypingHandler;
        public NewChatHandler newChatHandler;
        public NotificationListenerHandler notificationListenerHandler;
        public ReadReceiptHandler readReceiptHandler;
        public SendPrivateMessageHandler sendPrivateMessageHandler;
        public SyncMessagesHandler syncMessagesHandler;
        public UpdateConversationDetailsHandler updateConversationDetailsHandler;
        public UpdateConversationStatusHandler updateConversationStatusHandler;

        // Following variables are used to persist connections (keyed by OrganizationId for multi-tenancy)

        public static readonly ConcurrentDictionary<int, List<SuperAdminConnection>> superAdminConnectionsByOrg = new ConcurrentDictionary<int, List<SuperAdminConnection>>();
        public static readonly ConcurrentDictionary<int, List<GroupAdminConnection>> groupAdminConnectionsByOrg = new ConcurrentDictionary<int, List<GroupAdminConnection>>();

        // Backward-compatible accessors for handlers
        public static List<SuperAdminConnection> superAdminConnections => GetSuperAdminConnections(0);
        public static List<GroupAdminConnection> groupAdminConnections => GetGroupAdminConnections(0);

        public static List<SuperAdminConnection> GetSuperAdminConnections(int orgId)
        {
            return superAdminConnectionsByOrg.GetOrAdd(orgId, _ => new List<SuperAdminConnection>());
        }

        public static List<GroupAdminConnection> GetGroupAdminConnections(int orgId)
        {
            return groupAdminConnectionsByOrg.GetOrAdd(orgId, _ => new List<GroupAdminConnection>());
        }

        private DbOperations dbOperations;

        public ChatHub(converzaContext context)
        {
            _context = context;
            dbOperations = new DbOperations(context);
            commonHandler = new CommonHandler(this, _context);

            updateConversationStatusHandler = new UpdateConversationStatusHandler(this, _context, commonHandler);
            agentJoinedHandler = new AgentJoinedHandler(this, _context, commonHandler);
            assignChatHandler = new AssignChatHandler(this, _context, commonHandler);
            assingnedChatListenerHandler = new AssignedChatListenerHandler(this, _context, commonHandler);
            customerJoinedFromMobileHandler = new CustomerJoinedFromMobileHandler(this, _context, commonHandler);
            customerJoinedFromWidgetHandler = new CustomerJoinedFromWidgetHandler(this, _context, commonHandler);
            indicateTypingHandler = new IndicateTypingHandler(this, _context, commonHandler);
            newChatHandler = new NewChatHandler(this, _context, commonHandler);
            notificationListenerHandler = new NotificationListenerHandler(this, _context, commonHandler);
            readReceiptHandler = new ReadReceiptHandler(this, _context, commonHandler);
            sendPrivateMessageHandler = new SendPrivateMessageHandler(this, _context, commonHandler);
            syncMessagesHandler = new SyncMessagesHandler(this, _context, commonHandler);
            updateConversationDetailsHandler = new UpdateConversationDetailsHandler(this, _context, commonHandler);

            LoadAppSettings(); // CODE TODO: Consider loading app settings on app startup rather
        }

        // This property is called to get connection id of chathub. Used to talk to chathub going forward.
        public string GetConnectionId() => Context.ConnectionId;

        // TODO: CustomerJoinedFromWidget and CustomerJoinedFromMobile can be merged into one function to remove duplicate code
        // When customer joins from web widget map group id and customer together on hub
        public async Task CutomerJoinedFromWidget(Guid channelId, long customerId)
        {
            await customerJoinedFromWidgetHandler.CutomerJoinedFromWidget(channelId, customerId);
        }

        // When customer joins from mobile map group id ad customer together on hub
        public async Task CustomerJoinedFromMobile(Guid channelId, long customerId, string mobiletoken)
        {
            await customerJoinedFromMobileHandler.CustomerJoinedFromMobile(channelId, customerId, mobiletoken);
        }

        // Initiated by customer end. It is called on every message.
        // Some of the operations include:
        // Creating new customer 
        // Updating customer information
        // Create conversation and its details, update conversation everytime, detail is created every
        // For a new coversation create a conversation group using conversationuid.
        // Join customer and global level users
        public async Task<ConversationVM> NewChat(CustomerChatVM customerChatVM, bool IsSingleMessage = true)
        {
            return await newChatHandler.NewChat(customerChatVM, IsSingleMessage);
        }
        
        public async Task<List<ConversationVM>> BulkNewChat(List<CustomerChatVM> customerChatVMList)
        {
            WriteRequestLog(RequestLogMessages.BulkNewChat, JsonConvert.SerializeObject(customerChatVMList)); // Request logging

            BulkNewChatVM bulkNewChat = new BulkNewChatVM();
            List<ConversationVM> conversationVMList = new List<ConversationVM>();

            foreach (CustomerChatVM customerChatVM in customerChatVMList)
            {
               conversationVMList.Add(await NewChat(customerChatVM, false));
            }

            bulkNewChat.conversationVMList = conversationVMList;

            if (customerChatVMList.Count > 0)
            {
                WriteRequestLog(ClientSideListeners.BulkNewChatListener, JsonConvert.SerializeObject(bulkNewChat)); // Request logging
                await Clients.Caller.SendAsync(ClientSideListeners.BulkNewChatListener, bulkNewChat); // Added specially for mobile apps
            }

            return conversationVMList;
        }

        // It will be invoked by admin side for the first time
        // When connection is created between agent and customer it will also be used from customer end
        public async Task<ConversationVM> SendPrivateMessage(PrivateChat privateChat)
        {
            return await sendPrivateMessageHandler.SendPrivateMessage(privateChat);
        }

        public async Task<List<ConversationVM>> BulkSendPrivateMessage(List<PrivateChat> privateChatList)
        {
            WriteRequestLog(RequestLogMessages.BulkSendPrivateMessage, JsonConvert.SerializeObject(privateChatList)); // Request logging

            BulkSendPrivateMessageVM bulkSendPrivateMessageVM = new BulkSendPrivateMessageVM();
            List<ConversationVM> conversationVMList = new List<ConversationVM>();

            foreach (PrivateChat privateChat in privateChatList)
            {
                conversationVMList.Add(await SendPrivateMessage(privateChat));
            }

            bulkSendPrivateMessageVM.conversationVMList = conversationVMList;

            if (conversationVMList.Count > 0)
            {
                WriteRequestLog(ClientSideListeners.BulkSendPrivateMessageListener, JsonConvert.SerializeObject(bulkSendPrivateMessageVM)); // Request logging
                Clients.Caller.SendAsync(ClientSideListeners.BulkSendPrivateMessageListener, bulkSendPrivateMessageVM); // Added specially for mobile apps
            }

            return conversationVMList;
        }

        public async Task AgentJoined(long agentId, int callerAppType, bool isReconnect = false)
        {
            await agentJoinedHandler.AgentJoined(agentId, callerAppType, isReconnect);
        }

        public async Task AssignChat(List<long> groupIds, long conversationId, string groupName, long agentId)
        {
            await assignChatHandler.AssignChat(groupIds, conversationId, groupName, agentId);
        }

        public async Task AssingnedChatListener(long groupId, long conversationId, string groupName, long agentId)
        {
            await assingnedChatListenerHandler.AssingnedChatListener(groupId, conversationId, groupName, agentId);
        }

        public async Task UpdateConversationDetails(string conversationId, int triggerEvent)
        {
            await updateConversationDetailsHandler.UpdateConversationDetails(conversationId, triggerEvent);
        }

        public async Task NotificationListener(string groupName, long conversationId, long? agentId)
        {
            await notificationListenerHandler.NotificationListener(groupName, conversationId, agentId);
        }

        public async Task UpdateConversationStatus(ConversationStatus model)
        {
            await updateConversationStatusHandler.UpdateConversationStatus(model);
        }

        // Called by mobile, web (customer & admin)
        public async Task IndicateTyping(IndicateTyping model)
        {
            await indicateTypingHandler.IndicateTyping(model);
        }

        public async Task ReadReceipt(ReadReceiptVM model)
        {
            await readReceiptHandler.ReadReceipt(model);
        }

        public async Task SyncMessages(long customerId, long lastconversationdetailsId)
        {
            await syncMessagesHandler.SyncMessages(customerId, lastconversationdetailsId);
        }
    }
}
