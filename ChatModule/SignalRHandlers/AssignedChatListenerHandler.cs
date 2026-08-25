using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class AssignedChatListenerHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public AssignedChatListenerHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
        }

        public async Task AssingnedChatListener(long groupId, long conversationId, string groupName, long agentId)
        {
            try
            {
                List<Usermaster> agents = _dbOperations.GetUserMasterAll();
                Conversation conversation = _dbOperations.GetConversation(conversationId);
                int orgId = conversation.Organizationid;

                var assignedAgent = agents.Where(x => x.Userid == agentId).FirstOrDefault();
                var previousAgent = agents.Where(x => x.Userid == conversation.Agentid).FirstOrDefault();
                Conversationdetail conversationdetail = _dbOperations.GetLastConversationDetails(conversation.Conversationuid);
                Fcmconfiguration fcmconfiguration = _dbOperations.GetFcmConfiguration(conversationdetail.Isfromwidget ?? false);
                int FcmNotificationsCount = _dbOperations.UpdateFcmNotificationsCount(agentId);
                AssignedConversationNotify assignedConversationNotify = new AssignedConversationNotify
                {
                    ConversationUId = conversation.Conversationuid,
                    CustomerId = conversation.Customerid ?? 0,
                    GroupId = groupId,
                    PreviousGroupId = conversation.Groupid,
                    GroupName = groupName,
                    ConversationId = conversation.Conversationid,
                    AgentName = assignedAgent?.Firstname,
                    Timestamp = Convert.ToDateTime(conversation.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")),//conversation.Timestamp,
                    AgentId = agentId
                };

                string notifyMessage = string.Format(Messages.ChatHasBeenAssignedToGroup, groupName);

                if (agentId > 0)
                {
                    notifyMessage = string.Format(Messages.ChatHasBeenAssignedToAgent, assignedAgent.Firstname);
                    if (assignedAgent.DeviceToken != null)
                    {
                        FcmNotifications.FcmNotifications.SendNotification(assignedAgent.Firstname, Messages.NewChatAssigned, assignedAgent.DeviceToken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);
                    }
                    assignedConversationNotify.NotifyMessage = notifyMessage;
                }

                if (!string.IsNullOrEmpty(previousAgent?.Userconnectionid) || !string.IsNullOrEmpty(previousAgent?.Mobileuserconnectionid))
                {
                    FcmNotifications.FcmNotifications.SendNotification(previousAgent.Firstname, Messages.ChatAssignedToAnotherAgent, previousAgent.DeviceToken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);
                }

                int triggerEvent = (groupId > 0 && agentId > 0) ? Convert.ToInt32(CommonFunctions.Tiggerevent.AssignedToAgent) :
                    groupId > 0 ? Convert.ToInt32(CommonFunctions.Tiggerevent.AssignedToGroup) : Convert.ToInt32(CommonFunctions.Tiggerevent.AssignedToAgent);

                //await UpdateConversationDetails(conv.Conversationuid, Tiggerevent);
                var saveMessages = await _commonHandler.SaveConversationDetails((long)conversation.Customerid, agentId > 0 ? agentId : 0, conversation.Conversationuid,
                                                     notifyMessage, false, triggerEvent, groupId > 0 ? groupId : 0, string.Empty, string.Empty, string.Empty, string.Empty, "test", string.Empty, Guid.NewGuid().ToString(), ConversationTypes.System, false); // Get timezone dynamic instead of test

                //notify all groups connected with this conversation that conversation has been assigned to another group           
                string groupNameFiltered = _dbOperations.GetUserGroupName(groupId);

                if (agentId > 0 && (!String.IsNullOrEmpty(previousAgent?.Userconnectionid) || !String.IsNullOrEmpty(previousAgent?.Mobileuserconnectionid)))
                {
                    // Add previous agent connection
                    List<string> connectionIds = new List<string>();

                    if (!String.IsNullOrEmpty(previousAgent?.Userconnectionid))
                        connectionIds.Add(previousAgent.Userconnectionid);

                    if (!string.IsNullOrEmpty(previousAgent?.Mobileuserconnectionid))
                        connectionIds.Add(previousAgent.Mobileuserconnectionid);

                    // Add new agent connection

                    if (!String.IsNullOrEmpty(assignedAgent?.Userconnectionid))
                        connectionIds.Add(assignedAgent.Userconnectionid);

                    if (!string.IsNullOrEmpty(assignedAgent?.Mobileuserconnectionid))
                        connectionIds.Add(assignedAgent.Mobileuserconnectionid);

                    // Add super admin connections
                    foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                    {
                        if(!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                            connectionIds.Add(superAdminConnection.AdminConnectionId);

                        if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                            connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                    }

                    // Add group admin connections
                    List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)conversation.Groupid)).ToList();
                    foreach (var groupAdminConnection in groupAdminConnectionFiltered)
                    {
                        if(!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                        if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                    }

                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.AssignChat, assignedConversationNotify);

                }
                else
                {
                    await _chatHub.Clients.Groups($"{orgId}_{groupNameFiltered}").SendAsync(ClientSideListeners.AssignChat, assignedConversationNotify);
                }

                bool isGroupChanged = false;

                if (conversation.Groupid != null && groupId >= 0 && conversation.Groupid != groupId)
                {
                    isGroupChanged = true;
                }

                if (isGroupChanged) // Inform previous group agents and managers that this chat has group has been moved
                {
                    string notifyMessage1 = string.Format(Messages.ChatHasBeenAssignedToGroup, groupName);

                    string groupChangedTempChatId = Guid.NewGuid().ToString();

                    long groupChangedConversationDetailId = await _commonHandler.SaveConversationDetails((long) conversation.Customerid,
                                        0,
                                        conversation.Conversationuid,
                                        notifyMessage1,
                                        false,
                                        Convert.ToInt32(Tiggerevent.ConversationGroupChanged),
                                        (int)conversation.Groupid, null, null, null, null,
                                        "test", null, groupChangedTempChatId, ConversationTypes.System, false);

                    ChatGroupChangedVM chatGroupChangedVM = new ChatGroupChangedVM();
                    chatGroupChangedVM.NotifyMessage = notifyMessage;
                    chatGroupChangedVM.ConversationId = conversation.Conversationid;
                    chatGroupChangedVM.ConversationUid = conversation.Conversationuid;
                    chatGroupChangedVM.TempChatId = groupChangedTempChatId;
                    chatGroupChangedVM.ConversationDetailId = groupChangedConversationDetailId;
                    chatGroupChangedVM.GroupId = groupId;
                    chatGroupChangedVM.PreviousGroupId = (long)conversation.Groupid;
                    chatGroupChangedVM.GroupName = groupName;
                    chatGroupChangedVM.CustomerId = conversation.Customerid ?? 0;

                    // Add previous agent connection
                    List<string> connectionIds = new List<string>();

                    // Add agent information
                    if (conversation.Agentid != null && conversation.Agentid > 0)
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
                }

                //Update assigned coversation                
                conversation.Agentid = agentId > 0 ? agentId : 0;
                conversation.Groupid = groupId;
                conversation.Replycount = 0;
                conversation.Isagentreplied = false;
                conversation.Status = (int)CommonFunctions.ConversationStatus.Assigned;

                _dbOperations.UpdateConversation(conversation);
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.AssignedChatListener, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.AssignedChatListener + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
