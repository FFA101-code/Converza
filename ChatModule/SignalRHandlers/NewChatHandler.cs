using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.Customers;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class NewChatHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;
        private readonly converzaContext _context;

        public NewChatHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _context = context;
            _dbOperations = new DbOperations(context);
        }

        public async Task<ConversationVM> NewChat(CustomerChatVM customerChatVM, bool IsSingleMessage = true)
        {

            if(customerChatVM.CallerAppType != (int)CallerAppType.Facebook && customerChatVM.CallerAppType != (int)CallerAppType.WhatsApp)
            {
                // This should be passed from the client side
                customerChatVM.ConnectionId = _chatHub.Context.ConnectionId;
            }
            

            WriteRequestLog(RequestLogMessages.NewChat, JsonConvert.SerializeObject(customerChatVM)); // Request logging

            ConversationVM conversationVM = new ConversationVM();
            UnSeenConversation _unSeenConversation = new UnSeenConversation(); // Used to store count of unseen messages against conversationuid

            try
            {
                long conversationId = 0;
                long conversationDetailId = 0;

                // Return the flow if temp chat id is null or empty
                if (string.IsNullOrEmpty(customerChatVM.TempChatId))
                {
                    WriteRequestLog("Temp chat is can not be null.", "Temp chat is can not be null.");
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, "Temp chat is can not be null.");

                    conversationVM.ErrorCode = ErrorCodes.ErrorCode105;
                    conversationVM.ErrorCodeDescription = ErrorCodes.ErrorCode105Desc;
                    return conversationVM;
                }

                // Return the flow if temp chat id is alreayd proceed
                if (string.IsNullOrEmpty(customerChatVM.TempChatId))
                {
                    WriteRequestLog("Chat already exists.", "Temp Chat Id: " + customerChatVM.TempChatId);
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, "Chat already exists.");

                    conversationVM.TempChatId = customerChatVM.TempChatId;
                    conversationVM.ErrorCode = ErrorCodes.ErrorCode104;
                    conversationVM.ErrorCodeDescription = ErrorCodes.ErrorCode104Desc;
                    return conversationVM;
                }

                Conversationdetail alreadyProcessedMessage = _dbOperations.GetConversationDetailByTempChatId(customerChatVM.TempChatId);
                // Return the flow if temp chat id is already proceed
                if (alreadyProcessedMessage != null)
                {
                    Customer customer = _dbOperations.GetCustomer(alreadyProcessedMessage.Fromuserid);
                    WriteRequestLog("Chat already proceseed. Creating object to return.", "Temp Chat Id: " + customerChatVM.TempChatId);
                    conversationVM.Id = alreadyProcessedMessage.Id;
                    conversationVM.CustomerId = customer.Id;
                    conversationVM.CustomerName = customer?.Fullname ?? "";
                    conversationVM.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                    conversationVM.Content = customerChatVM.Message ?? "";
                    conversationVM.ConversationUid = customerChatVM.ConversationUId;
                    conversationVM.IsFromWidget = customerChatVM.IsFromWidget;
                    conversationVM.TempChatId = string.IsNullOrEmpty(customerChatVM.TempChatId) ? "" : customerChatVM.TempChatId;
                    conversationVM.GroupId = customerChatVM.GroupId;
                    conversationVM.Type = customerChatVM.Type;
                    conversationVM.IsSeen = alreadyProcessedMessage.IsSeen;
                    conversationVM.Caption = customerChatVM.Caption;

                    // Take connection id based on check if from mobile extra
                    _chatHub.Clients.Caller.SendAsync(ClientSideListeners.NewChatReceiver, conversationVM); 

                    return conversationVM;
                }

                // Return flow if customer id is not passed
                if (customerChatVM.CustomerId == null)
                {
                    WriteErrorLog(ErrorCodes.ErrorCode101 + " - " + ErrorCodes.ErrorCode101Desc);
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ErrorCodes.ErrorCode101Desc);

                    conversationVM.ErrorCode = ErrorCodes.ErrorCode101;
                    conversationVM.ErrorCodeDescription = ErrorCodes.ErrorCode101Desc;
                    return conversationVM;
                }

                await CreateCustomer(customerChatVM);
                Customer sender = UpdateCustomer(customerChatVM); // Why in real time app we are updating customer entry on every message?

                // Return flow if invalid customer is passed
                if (sender == null)
                {
                    WriteErrorLog(ErrorCodes.ErrorCode102 + " - " + ErrorCodes.ErrorCode102Desc);
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ErrorCodes.ErrorCode102Desc);

                    conversationVM.ErrorCode = ErrorCodes.ErrorCode102;
                    conversationVM.ErrorCodeDescription = ErrorCodes.ErrorCode102Desc;
                    return conversationVM;
                }

                if (!string.IsNullOrEmpty(customerChatVM.Message.Trim()))
                {
                    // Get Conversation
                    Conversation conversation = _dbOperations.GetConversation(customerChatVM.ConversationUId);

                    bool isResolvedPrior = false;
                    bool isGroupChanged = false;

                    // Determine orgId for multi-tenancy
                    int orgId = customerChatVM.OrganizationId;

                    if(conversation != null)
                    {
                        isResolvedPrior = (bool)conversation.IsResolved;

                        if(conversation.Groupid != null && customerChatVM.GroupId >= 0 && conversation.Groupid != customerChatVM.GroupId)
                        {
                            isGroupChanged = true;
                        }
                    }

                    if (isResolvedPrior) // Reopen chat by client save message to database and call ConversationStatusListener to admin side
                    {
                        try
                        {
                            // Save chat has been resolved by customer to database
                            var agent = _dbOperations.GetUserMasterByUserId(conversation.Agentid);

                            if(conversation.Groupid != null && customerChatVM.GroupId >= 0 && conversation.Groupid != customerChatVM.GroupId)
                            {
                                conversation.Agentid = 0;
                                agent.Userconnectionid = "";
                                agent.Mobileuserconnectionid = "";
                            }
                            else if(agent != null && string.IsNullOrEmpty(agent.Userconnectionid) && string.IsNullOrEmpty(agent.Mobileuserconnectionid)) // Check availability of user against its mobile and web connection ids. 
                                                                                                                                                         // If both of them are empty change agent id to 0
                            {
                                conversation.Agentid = 0;
                                agent.Userconnectionid = "";
                                agent.Mobileuserconnectionid = "";
                            }

                            string notifyMessage = string.Format(Messages.ChatHasBeenReOpenedCustomer, sender.Fullname);

                            Conversationdetail conversationdetail = _dbOperations.GetLastConversationDetails(conversation.Conversationuid);
                            conversationdetail.Tiggerevent = (int)CommonFunctions.ConversationStatus.ReOpened;
                            await _commonHandler.SaveConversationDetails(conversationdetail.Fromuserid, conversationdetail.Touserid, conversation.Conversationuid, notifyMessage, false, conversationdetail.Tiggerevent, 0, null, null, null, null, conversationdetail.Timezone, conversationdetail.Caption, Guid.NewGuid().ToString(), ConversationTypes.System, false);

                            // Construct listener object
                            ConversationStatusVM conversationStatusListener = new ConversationStatusVM();
                            conversationStatusListener.CustomerId = conversationdetail.Fromuserid;
                            conversationStatusListener.AgentName = sender.Fullname;
                            conversationStatusListener.NotifyMessage = notifyMessage;
                            conversationStatusListener.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                            conversationStatusListener.IsResolved = false;
                            conversationStatusListener.ConversationUid = conversation.Conversationuid;
                            conversationStatusListener.ConversationId = conversation.Conversationid;
                            conversation.Status = (int)CommonFunctions.ConversationStatus.ReOpened;
                            conversation.Isagentreplied = false;
                            // Collect connection ids to send the listener against
                            List<string> connectionIds = new List<string>();

                            // Add super admin connections
                            foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                            {
                                if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                                    connectionIds.Add(superAdminConnection.AdminConnectionId);

                                if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                                    connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                            }

                            // Add group admin connections
                            List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)customerChatVM.GroupId)).ToList();
                            foreach (var groupAdminConnection in groupAdminConnectionFiltered)
                            {
                                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                                    connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                                    connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                            }

                            // Add agent connection ids
                            if (agent != null && !string.IsNullOrEmpty(agent.Userconnectionid) && !connectionIds.Contains(agent.Userconnectionid))
                                connectionIds.Add(agent.Userconnectionid);

                            if (agent != null && !string.IsNullOrEmpty(agent.Mobileuserconnectionid) && !connectionIds.Contains(agent.Mobileuserconnectionid))
                                connectionIds.Add(agent.Mobileuserconnectionid);

                            await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);

                            // Send fcm notification about chat has been reopened
                            Fcmconfiguration fcmconfiguration = _dbOperations.GetFcmConfiguration(conversationdetail.Isfromwidget ?? false);
                            int FcmNotificationsCount = _dbOperations.UpdateFcmNotificationsCount(agent.Userid);
                            await FcmNotifications.FcmNotifications.SendNotification(agent?.Username, notifyMessage, agent?.DeviceToken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);

                        }
                        catch (Exception exception)
                        {
                            WriteErrorLog("Customer reopened chat exception", exception);
                            await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, "Customer reopened chat exception" + "\n" + exception.Message + "\n" + exception.StackTrace);
                        }
                    }

                    if(isGroupChanged) // Inform previous group agents and managers that this chat has group has been moved
                    {
                        conversation.Agentid = 0;
                        conversation.Status = (int)CommonFunctions.ConversationStatus.Unassigned;
                        conversation.Isagentreplied = false;

                        string groupName = _dbOperations.GetUserGroup(customerChatVM.GroupId).Groupname;
                        string notifyMessage = string.Format(Messages.ChatHasBeenAssignedToGroup, groupName);

                        string groupChangedTempChatId = Guid.NewGuid().ToString();

                        long groupChangedConversationDetailId = await _commonHandler.SaveConversationDetails(conversationVM.CustomerId,
                                            0,
                                            conversation.Conversationuid,
                                            notifyMessage,
                                            false,
                                            Convert.ToInt32(Tiggerevent.ConversationGroupChanged),
                                            (int)conversation.Groupid, null, null, null, null,
                                            customerChatVM.Timezone, null, groupChangedTempChatId, ConversationTypes.System, false);

                        ChatGroupChangedVM chatGroupChangedVM = new ChatGroupChangedVM();
                        chatGroupChangedVM.NotifyMessage = notifyMessage;
                        chatGroupChangedVM.ConversationId = conversation.Conversationid;
                        chatGroupChangedVM.ConversationUid = conversation.Conversationuid;
                        chatGroupChangedVM.TempChatId = groupChangedTempChatId;
                        chatGroupChangedVM.ConversationDetailId = groupChangedConversationDetailId;
                        chatGroupChangedVM.GroupId = customerChatVM.GroupId;
                        chatGroupChangedVM.PreviousGroupId = (long)conversation.Groupid;
                        chatGroupChangedVM.GroupName = groupName;
                        chatGroupChangedVM.CustomerId = (int)customerChatVM.CustomerId;
                        chatGroupChangedVM.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));

                        // Add previous agent connection
                        List<string> connectionIds = new List<string>();

                        // Add agent information
                        if(conversation.Agentid != null && conversation.Agentid > 0)
                        {
                            var agent = _dbOperations.GetUserMasterByUserId(conversation.Agentid);

                            if (!string.IsNullOrEmpty(agent.Userconnectionid))
                                connectionIds.Add(agent.Userconnectionid);

                            if (!string.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                connectionIds.Add(agent.Mobileuserconnectionid);
                        }

                        // Add super admin connections
                        foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                        {
                            if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                                connectionIds.Add(superAdminConnection.AdminConnectionId);

                            if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                                connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                        }

                        // Add group admin connections
                        List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)conversation.Groupid)).ToList();
                        foreach (var groupAdminConnection in groupAdminConnectionFiltered)
                        {
                            if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                            if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                        }

                        _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.ChatGroupChangedListener, chatGroupChangedVM);
                        WriteRequestLog(ClientSideListeners.ChatGroupChangedListener, JsonConvert.SerializeObject(chatGroupChangedVM)); // Request logging
                    }

                    if (conversation != null)
                    {
                        // Update Conversation
                        (conversationId, conversationDetailId) = await UpdateConversation(customerChatVM, conversation);
                    }
                    else
                    {
                        // Create Conversation
                        (conversationId, conversationDetailId) = await CreateConversation(customerChatVM, sender);

                        // Try auto-assignment for new conversations
                        try
                        {
                            var autoAssignService = new ChatModule.Services.AutoAssignmentService(_context);
                            long assignedAgentId = await autoAssignService.TryAutoAssign(conversationId, orgId, customerChatVM.GroupId);
                            if (assignedAgentId > 0)
                            {
                                WriteRequestLog("AutoAssignment", "Conversation " + conversationId + " auto-assigned to agent " + assignedAgentId);
                            }
                        }
                        catch (Exception autoAssignEx)
                        {
                            WriteErrorLog("AutoAssignment", autoAssignEx);
                        }
                    }

                    // Used to populate different objects
                    Conversation chat = _dbOperations.GetConversation(conversationId);

                    // Used in sending notifications
                    MessageViewModel conversations = await PopulateMessageViewModel(customerChatVM, chat);

                    // Will be shared in the response of new chat invoke
                    PopulateConversationViewModel(customerChatVM, conversationVM, sender, chat);

                    // Id of conversation details
                    conversationVM.Id = conversationDetailId;

                    // Don't send NewChatReceiver event for bulk messages
                    if (IsSingleMessage)
                    {
                        WriteRequestLog(RequestLogMessages.NewChatReceiver, JsonConvert.SerializeObject(conversationVM)); // Request Logging
                        _chatHub.Clients.Caller.SendAsync(ClientSideListeners.NewChatReceiver, conversationVM); // Added specially for mobile apps
                    }

                    _unSeenConversation.unSeenConversationlist = _dbOperations.GetUnSeenConversations();
                    _chatHub.Clients.Caller.SendAsync(ClientSideListeners.UnSeenConversationCountListener, _unSeenConversation);

                    WriteRequestLog(RequestLogMessages.UnseenConversationList, JsonConvert.SerializeObject(_unSeenConversation));

                    if (conversation != null && ((conversation.Groupid == 0 && conversation.Agentid > 0) || (conversation.Groupid > 0 && conversation.Agentid > 0)))
                    {
                        // When assigned to agent directly
                        SendMessageAssignedtoAgentDirectly(_unSeenConversation, conversationVM, conversation, conversations, orgId);
                    }
                    else
                    {
                        string groupName = string.Empty;

                        // First attempt to get group id
                        if (customerChatVM.GroupId > 0)
                        {
                            // Get group name
                            groupName = _dbOperations.GetUserGroup(customerChatVM.GroupId).Groupname;
                        }

                        // Second attempt to get group id
                        if(conversation !=null && conversation.Groupid != null && conversation.Groupid > 0)
                        {
                            // Get group id from conversation object
                            groupName = _dbOperations.GetUserGroup(conversation.Groupid).Groupname;
                        }

                        if (string.IsNullOrEmpty(groupName))
                        {
                            // When not in any group
                            SendMessageNotInGroup(_unSeenConversation, conversations, orgId);
                        }
                        else
                        {
                            // When chat should be in group it is sent to all users of that group
                            SendMessageInGroup(_unSeenConversation, customerChatVM, conversationVM, conversations, groupName, orgId);
                        }
                    }

                    
                }
                else
                {
                    // Retrun flow if message is empty

                    WriteErrorLog(ErrorCodes.ErrorCode103 + " - " + ErrorCodes.ErrorCode103Desc);

                    conversationVM.ErrorCode = ErrorCodes.ErrorCode103;
                    conversationVM.ErrorCodeDescription = ErrorCodes.ErrorCode103Desc;
                    return conversationVM;
                }
            }
            catch (Exception exception)
            {
                WriteErrorLog(ServerSideListeners.NewChat, exception);
                _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.NewChat + "\n" + exception.Message + "\n" + exception.StackTrace);
            }

            return conversationVM;
        }

        public async Task CreateCustomer(CustomerChatVM customerChatVM)
        {
            // Following code is for non registered converza user. 
            // For existing converza users we get CustomerId anything other then 0 and -1.

            if (customerChatVM.CustomerId == 0) // Registered customer on the end of app where chat module is integrated
            {
                if (!string.IsNullOrEmpty(customerChatVM.Name) || !string.IsNullOrEmpty(customerChatVM.Emailaddress))
                {
                    // Create customer
                    customerChatVM.CustomerId = CreateCustomer(customerChatVM.ConnectionId, customerChatVM.Name, customerChatVM.Emailaddress, customerChatVM.ContactNo, customerChatVM.Cnic, customerChatVM.Mobiletoken, customerChatVM.CallerAppType);

                    WriteRequestLog(ServerSideListeners.NewChat, "Customer created with id: " + customerChatVM.CustomerId);
                }
            }
            else if (customerChatVM.CustomerId == -1) // For non registered user in the parent app
            {
                // Create customer
                customerChatVM.CustomerId = CreateCustomer(customerChatVM.ConnectionId, customerChatVM.Name, customerChatVM.Mobiletoken, null, null, null, customerChatVM.CallerAppType);

                WriteRequestLog(ServerSideListeners.NewChat, "Customer created with id: " + customerChatVM.CustomerId);
            }
        }

        public Customer UpdateCustomer(CustomerChatVM customerChatVM)
        {
            // Get customer
            Customer sender = _dbOperations.GetCustomer(customerChatVM.CustomerId);

            if (sender != null)
            {
                WriteRequestLog(RequestLogMessages.Sender, JsonConvert.SerializeObject(sender)); // Request logging

                sender.Fullname = string.IsNullOrEmpty(customerChatVM.Name) ? sender.Fullname : customerChatVM.Name;
                sender.Emailaddress = string.IsNullOrEmpty(customerChatVM.Emailaddress) ? sender.Emailaddress : customerChatVM.Emailaddress;
                sender.Contactno = string.IsNullOrEmpty(customerChatVM.ContactNo) ? sender.Contactno : customerChatVM.ContactNo;
                sender.Cnic = string.IsNullOrEmpty(customerChatVM.Cnic) ? sender.Cnic : customerChatVM.Cnic;
                _dbOperations.UpdateCustomer(sender); // Update customer
                WriteRequestLog(ServerSideListeners.NewChat, "Customer updated with id: " + customerChatVM.CustomerId);
            }

            return sender;
        }

        public async Task<(long, long)> CreateConversation(CustomerChatVM customerChatVM, Customer sender)
        {
            // Create conversation
            long conversationId = await _commonHandler.SaveConversation(customerChatVM.Message, customerChatVM.UserId ?? 0, sender?.Id, customerChatVM.GroupId,
                                                    customerChatVM.Source, customerChatVM.IsResolved, customerChatVM.ConversationUId,
                                                    customerChatVM.PageId, customerChatVM.PageName, customerChatVM.Type, customerChatVM.Timezone, customerChatVM.Caption);

            // Get group name
            string groupName = _dbOperations.GetUserGroup(customerChatVM.GroupId)?.Groupname;
            string messageToSave = string.Empty;
            int assignedTogroup = 0;

            if (!string.IsNullOrEmpty(groupName))
            {
                messageToSave = string.Format(Messages.NewChatReceivedInGroup, groupName);
                assignedTogroup = Convert.ToInt32(Tiggerevent.AssignedToGroup);
            }
            else
            {
                messageToSave = Messages.NewChatReceived;
                assignedTogroup = Convert.ToInt32(Tiggerevent.InitialConversation);
            }

            // Create conversation details for notification by default type system
            long conversationDetailId = await _commonHandler.SaveConversationDetails((long)customerChatVM.CustomerId, customerChatVM.UserId ?? 0, customerChatVM.ConversationUId,
                                                    messageToSave, customerChatVM.IsFromWidget, assignedTogroup,
                                                    customerChatVM.GroupId, customerChatVM.DocumentOrignalname,
                                                    customerChatVM.DocumentName, customerChatVM.DocumentType, customerChatVM.Icon, customerChatVM.Timezone, customerChatVM.Caption, Guid.NewGuid().ToString(), ConversationTypes.System, false);
            if (conversationDetailId > 0)
            {
                // Create conversation detail: This is actual message with type "Message"
                conversationDetailId = await _commonHandler.SaveConversationDetails((long)customerChatVM.CustomerId, customerChatVM.UserId ?? 0, customerChatVM.ConversationUId,
                                                    customerChatVM.Message, customerChatVM.IsFromWidget,
                                                    Convert.ToInt32(Tiggerevent.Conversation),
                                                    customerChatVM.GroupId, customerChatVM.DocumentOrignalname,
                                                    customerChatVM.DocumentName, customerChatVM.DocumentType, customerChatVM.Icon, customerChatVM.Timezone, customerChatVM.Caption, customerChatVM.TempChatId, customerChatVM.Type, true);


            }

            return (conversationId, conversationDetailId);
        }

        public async Task<(long, long)> UpdateConversation(CustomerChatVM customerChatVM, Conversation conversation)
        {
            long conversationId;
            if (conversation.IsResolved ?? false)
            {
                conversation.IsResolved = false;
                conversation.Status = 0;
            }

            conversationId = conversation.Conversationid;
            conversation.Groupid = customerChatVM.GroupId > 0 ? customerChatVM.GroupId : conversation.Groupid;

            long conversationDetailId = await _commonHandler.SaveConversationDetails((long)customerChatVM.CustomerId, conversation.Agentid ?? 0, customerChatVM.ConversationUId,
                                                customerChatVM.Message, customerChatVM.IsFromWidget,
                                                Convert.ToInt32(Tiggerevent.Conversation),
                                                conversation.Groupid ?? 0, customerChatVM.DocumentOrignalname,
                                                customerChatVM.DocumentName, customerChatVM.DocumentType, customerChatVM.Icon, customerChatVM.Timezone, customerChatVM.Caption, customerChatVM.TempChatId, customerChatVM.Type, customerChatVM.Type == ConversationTypes.WelcomeMessage || customerChatVM.Type == ConversationTypes.File || customerChatVM.Type == ConversationTypes.Text ? true: false );

            conversation.Agentid = conversation.Agentid == null ? customerChatVM.AgentId : conversation.Agentid;
            conversation.Content = customerChatVM.Message;
            conversation.Timestamp = DateTime.Now.ToUniversalTime();
            conversation.IsSeen = false;
            conversation.Caption = customerChatVM.Caption;
            conversation.ConversationType = customerChatVM.Type; // Haseeb farmaeshi program
            _dbOperations.UpdateConversation(conversation);

            return (conversationId, conversationDetailId);
        }

        public async Task<MessageViewModel> PopulateMessageViewModel(CustomerChatVM customerChatVM, Conversation conversation)
        {
            MessageViewModel conversations = new MessageViewModel();
            conversations.FromUserId = conversation.Agentid ?? 0;
            conversations.GroupId = conversation.Groupid ?? 0;
            conversations.ConversationId = conversation.Conversationid;
            conversations.Content = conversation.Content;
            conversations.Timestamp = Convert.ToDateTime(conversation.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")); //chats.Timestamp,
            conversations.CustomerName = _dbOperations.GetCustomer(conversation.Customerid)?.Fullname;
            conversations.Sender = _dbOperations.GetUserMasterByUserId(conversation.Agentid)?.Username;
            conversations.Source = conversation.Source ?? "";
            conversations.GroupName = _dbOperations.GetUserGroup(conversation.Groupid)?.Groupname ?? "";
            conversations.ForwardedTo = ""; // TODO: need to implement
            conversations.ConversationUid = conversation.Conversationuid;
            conversations.IsAgentReplied = conversation.Isagentreplied;
            conversations.PageId = conversation.PageId ?? "";
            conversations.PageName = conversation.PageName ?? "";
            conversations.ConversationType = conversation.ConversationType;
            conversations.Status = conversation.Status;
            conversations.IsResolved = conversation.IsResolved ?? false;
            conversations.CustomerId = conversation.Customerid ?? 0;
            conversations.IsSeen = conversation.IsSeen;
            conversations.Caption = conversation.Caption;
            conversations.Sender = conversations.Sender == null ? "" : conversations.Sender;
            conversations.files = new List<Files>();
            conversations.files.Add(new Files
            {
                DocumentName = customerChatVM.DocumentName ?? "",
                Type = customerChatVM.DocumentType ?? "",
                URL = customerChatVM.Type == "file" ? await GetPreSignedUrl(customerChatVM.DocumentName, AwsS3AccessKey, AwsS3SecretKey, AwsS3BucketName) : string.Empty,
                Icon = customerChatVM.Icon ?? ""
            });
            conversations.TempChatId = customerChatVM.TempChatId;
            return conversations;
        }

        public void PopulateConversationViewModel(CustomerChatVM customerChatVM, ConversationVM conversationVM, Customer sender, Conversation conversation)
        {
            conversationVM.CustomerId = (long)sender.Id;
            conversationVM.CustomerName = sender?.Fullname ?? "";
            conversationVM.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            conversationVM.Content = customerChatVM.Message ?? "";
            conversationVM.ConversationUid = customerChatVM.ConversationUId;
            conversationVM.IsFromWidget = customerChatVM.IsFromWidget;
            conversationVM.TempChatId = string.IsNullOrEmpty(customerChatVM.TempChatId) ? "" : customerChatVM.TempChatId;
            conversationVM.GroupId = customerChatVM.GroupId;
            conversationVM.Type = customerChatVM.Type;
            conversationVM.IsSeen = conversation.IsSeen;
            conversationVM.Caption = customerChatVM.Caption;
        }

        public async Task SendMessageInGroup(UnSeenConversation _unSeenConversation, CustomerChatVM customerChatVM, ConversationVM conversationVM, MessageViewModel conversations, string groupName, int orgId)
        {
            _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.Notification, conversations);

            WriteRequestLog(RequestLogMessages.NotificationListner, JsonConvert.SerializeObject(conversations)); // Request Logging

            _unSeenConversation.unSeenConversationlist = _dbOperations.GetUnSeenConversations();
            _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.UnSeenConversationCountListener, _unSeenConversation);

            // CODE QUERY: Why we are not sending notifications to super admins and group admins?

            // Notify group agents by push notification
            List<string> deviceTokenList = GetDeviceTokens(customerChatVM.Channelid);

            if (deviceTokenList.Count > 0)
            {
                foreach (var item in deviceTokenList)
                {
                    if (item != null)
                    {
                        Fcmconfiguration fcmconfiguration = _dbOperations.GetFcmConfiguration(customerChatVM.IsFromWidget);
                        WriteRequestLog(RequestLogMessages.Fcmconfiguration, fcmconfiguration.Id.ToString());
                        int FcmNotificationsCount = _dbOperations.UpdateFcmNotificationsCount(conversationVM.CustomerId);
                        FcmNotifications.FcmNotifications.SendNotification(conversations.CustomerName, conversations.Content, item, conversations.ConversationUid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversations.Source);
                    }
                }
            }

            WriteRequestLog("Notification Sent", string.Format(RequestLogMessages.NotificationSentToGroup, groupName));
        }

        public async Task SendMessageNotInGroup(UnSeenConversation _unSeenConversation, MessageViewModel conversations, int orgId)
        {
            List<string> connectionIds = new List<string>();

            // Add super admin connections
            foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
            {
                if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                    connectionIds.Add(superAdminConnection.AdminConnectionId);

                if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                    connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
            }
                
            WriteRequestLog(RequestLogMessages.NotificationSentAgainstConnectionIds, JsonConvert.SerializeObject(connectionIds)); // Request Logging

            // Sent on Notification listener
            _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Notification, conversations);

            // Send unseend message on listener 
            _unSeenConversation.unSeenConversationlist = _dbOperations.GetUnSeenConversations();
            _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.UnSeenConversationCountListener, _unSeenConversation);
        }

        public async Task SendMessageAssignedtoAgentDirectly(UnSeenConversation _unSeenConversation, ConversationVM conversationVM, Conversation conversation, MessageViewModel conversations, int orgId)
        {
            conversationVM.AgentId = conversation.Agentid ?? 0;

            // Add agent connection
            List<string> connectionIds = new List<string>();
            Usermaster user = _dbOperations.GetUserMasterByUserId(conversationVM.AgentId);

            if(!String.IsNullOrEmpty(user.Userconnectionid))
                connectionIds.Add(user.Userconnectionid);

            if (!String.IsNullOrEmpty(user.Mobileuserconnectionid))
                connectionIds.Add(user.Mobileuserconnectionid);

            // Add super admin connections
            foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
            {
                if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                    connectionIds.Add(superAdminConnection.AdminConnectionId);

                if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                    connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
            }

            // Add group admin connections
            List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)conversation.Groupid)).ToList();
            foreach (var groupAdminConnection in groupAdminConnectionFiltered)
            {
                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                    connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                    connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
            }

            // Sent on Notification listener
            _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Notification, conversations);

            // Send unseend message on listener
            _unSeenConversation.unSeenConversationlist = _dbOperations.GetUnSeenConversations();
            _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.UnSeenConversationCountListener, _unSeenConversation);
        }

        // Other functions

        public long CreateCustomer(string connectionId, string name, string email = null, string contactNo = null, string cnic = null, string mobiletoken = null, int callerAppType = 1)
        {
            long clientId = 0;
            try
            {
                Customer customer = new Customer
                {
                    Fullname = string.IsNullOrEmpty(name) ? GenerateName(3) : name,
                    Emailaddress = email,
                    Contactno = contactNo,
                    Cnic = cnic,
                    Mobiletoken = mobiletoken
                };

                if (callerAppType == (int)CallerAppType.Widget || callerAppType == (int)CallerAppType.Facebook || callerAppType == (int)CallerAppType.WhatsApp)
                {
                    customer.Connectionid = connectionId;
                }
                else
                {
                    customer.Mobileconnectionid = connectionId;
                }

                _dbOperations.AddCustomer(customer);

                clientId = customer.Id;
            }
            catch (Exception exception)
            {
                WriteErrorLog(ExceptionMessages.CreateCustomer, exception);
            }
            return clientId;
        }

        private List<string> GetDeviceTokens(string channelId)
        {
            List<string> deviceTokenList = new List<string>();

            try
            {
                var channel = _dbOperations.GetChannel(channelId);

                List<long> groupAgentIds = _dbOperations.GetGroupAgentsByGroupId(1);

                if (groupAgentIds.Count > 0)
                {
                    deviceTokenList = GetDeviceTokensList(groupAgentIds);
                }

                return deviceTokenList;

            }
            catch (Exception ex)
            {
                return deviceTokenList;
            }
        }

        private List<string> GetDeviceTokensList(List<long> groupAgentIds)
        {
            List<string> deviceTokenList = new List<string>();

            foreach (var item in groupAgentIds)
            {
                var agentDetails = _dbOperations.GetUserMasterByUserId(item);
                deviceTokenList.Add(agentDetails.DeviceToken);
            }

            return deviceTokenList;
        }

    }
}
