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
using System.Reflection;
using System.Threading.Tasks;

namespace ChatModule.SignalRHandlers
{
    public class UpdateConversationStatusHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public UpdateConversationStatusHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context); 
        }

        public async Task UpdateConversationStatus(ConversationStatus model)
        {
            try
            {
                CommonFunctions.WriteRequestLog(RequestLogMessages.UpdateConversationStatus, JsonConvert.SerializeObject(model)); // Request Logging

                Conversation conversation = _dbOperations.GetConversation(model.ConversationUid);
                int orgId = conversation.Organizationid;
                var agent = _dbOperations.GetUserMasterByUserId(model.AgentId);

                string notifyMessage = string.Format(Messages.ChatHasBeenResolvedByAgent, model.AgentName);
                string notifyMessageGuid = Guid.NewGuid().ToString();
                conversation.IsResolved = true;

                if (model.Status == (int)CommonFunctions.ConversationStatus.Assigned)
                {
                    notifyMessage = string.Format(Messages.ChatHasBeenAssignedToAgent, model.AgentName);
                    conversation.IsResolved = false;
                }
                else if (model.Status == (int)CommonFunctions.ConversationStatus.ReOpened)
                {
                    notifyMessage = string.Format(Messages.ChatHasBeenReOpened, model.AgentName);
                    model.Status = conversation.Agentid > 0 ? 1 : 0;
                    conversation.IsResolved = false;
                }

                ConversationStatusVM conversationStatusListener = new ConversationStatusVM();
                conversationStatusListener.AgentName = model.AgentName;
                conversationStatusListener.NotifyMessage = notifyMessage;
                conversationStatusListener.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss"));// DateTime.Now;
                conversationStatusListener.IsResolved = conversation.IsResolved;
                conversationStatusListener.ConversationUid = model.ConversationUid;
                conversationStatusListener.ConversationId = model.ConversationId;
                conversationStatusListener.TempChatId = notifyMessageGuid;
                conversation.Status = model.Status;
                conversation.Agentid = model.AgentId;

                _dbOperations.UpdateConversation(conversation);

                Conversationdetail conversationdetail = _dbOperations.GetLastConversationDetails(model.ConversationUid);
                conversationdetail.Tiggerevent = model.Status == (int)CommonFunctions.ConversationStatus.Resolved ? (int)CommonFunctions.Tiggerevent.ConversationResolved :
                                                                 (int)CommonFunctions.ConversationStatus.Assigned;

                conversationStatusListener.CustomerId = conversationdetail.Fromuserid;

                await _commonHandler.SaveConversationDetails(conversationdetail.Fromuserid, conversationdetail.Touserid, model.ConversationUid, notifyMessage, false, conversationdetail.Tiggerevent, 0, null, null, null, null, conversationdetail.Timezone, conversationdetail.Caption, notifyMessageGuid, ConversationTypes.System, false);

                string groupName = model.GroupName;

                if(string.IsNullOrEmpty(model.GroupName) && conversation.Groupid !=null && conversation.Groupid > 0) // try getting group name from conversations table
                {
                    groupName = _dbOperations.GetUserGroupName(conversation.Groupid);
                }

                if (!string.IsNullOrEmpty(groupName))
                {
                    await _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);
                }
                else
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

                    // Add group admin connections
                    foreach (var groupAdminConnection in ChatHub.GetGroupAdminConnections(orgId))
                    {
                        if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                        if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                    }

                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);

                    if (!connectionIds.Contains(_chatHub.Context.ConnectionId))
                        await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);
                }

                Fcmconfiguration fcmconfiguration = _dbOperations.GetFcmConfiguration(conversationdetail.Isfromwidget ?? false);
                int FcmNotificationsCount = _dbOperations.UpdateFcmNotificationsCount(model.AgentId);
                await FcmNotifications.FcmNotifications.SendNotification(agent?.Username, notifyMessage, agent?.DeviceToken, model.ConversationUid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);

                if (model.Status == (int)CommonFunctions.ConversationStatus.Resolved)
                {
                    Organization organization = _dbOperations.GetOrganizationById(conversation.Organizationid);

                    long conversationDetailId = await _commonHandler.SaveConversationDetails(conversationdetail.Fromuserid, 
                                                                conversationdetail.Touserid, 
                                                                model.ConversationUid, 
                                                                organization.ChatResolvedMessage, 
                                                                false, 
                                                                conversationdetail.Tiggerevent, 
                                                                0, null, null, null, null, 
                                                                conversationdetail.Timezone, null, Guid.NewGuid().ToString(), ConversationTypes.Customer, true);

                    Customer customer = _dbOperations.GetCustomer(conversation.Customerid);
                   
                    if (customer != null)
                    {
                        conversationStatusListener.NotifyMessage = organization.ChatResolvedMessage;
                        conversationStatusListener.ConversationId = conversationDetailId;

                        if(!string.IsNullOrEmpty(customer.Connectionid))
                            await _chatHub.Clients.Client(customer.Connectionid).SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);
                        
                        if(!string.IsNullOrEmpty(customer.Mobileconnectionid))
                            await _chatHub.Clients.Client(customer.Mobileconnectionid).SendAsync(ClientSideListeners.ConversationStatus, conversationStatusListener);

                        CommonFunctions.WriteRequestLog(RequestLogMessages.UpdateConversationStatus, JsonConvert.SerializeObject(conversationStatusListener)); // Request Logging

                        // Send CSAT survey prompt if enabled
                        if (organization.CsatEnabled)
                        {
                            var csatData = new
                            {
                                ConversationUid = model.ConversationUid,
                                CsatQuestion = organization.CsatQuestion ?? "How would you rate your experience?",
                                OrganizationName = organization.Displayname ?? organization.Name
                            };

                            if (!string.IsNullOrEmpty(customer.Connectionid))
                                await _chatHub.Clients.Client(customer.Connectionid).SendAsync(ClientSideListeners.CsatSurveyListener, csatData);

                            if (!string.IsNullOrEmpty(customer.Mobileconnectionid))
                                await _chatHub.Clients.Client(customer.Mobileconnectionid).SendAsync(ClientSideListeners.CsatSurveyListener, csatData);
                        }
                    }

                }

            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.UpdateConversationStatus, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.UpdateConversationStatus + "\n" + exception.Message + "\n" + exception.StackTrace);
            }

        }


    }
}
