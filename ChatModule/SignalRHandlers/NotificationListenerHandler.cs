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
using ViewModels.Common;

namespace ChatModule.SignalRHandlers
{
    public class NotificationListenerHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public NotificationListenerHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context); 
        }

        public async Task NotificationListener(string groupName, long conversationId, long? agentId)
        {
            try
            {
                Conversation conversation = _dbOperations.GetConversation(conversationId);
                int orgId = conversation.Organizationid;
                Usermaster user = _dbOperations.GetUserMasterByUserId(agentId);

                MessageViewModel conversations = new MessageViewModel
                {
                    FromUserId = conversation.Agentid,
                    GroupId = conversation.Groupid,
                    ConversationId = conversation.Conversationid,
                    Content = conversation.Content,
                    Timestamp = Convert.ToDateTime(conversation.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")), //conversation.Timestamp,
                    CustomerName = _dbOperations.GetCustomer(conversation.Customerid)?.Fullname,
                    Sender = user?.Username,
                    Source = conversation.Source,
                    GroupName = _dbOperations.GetUserGroup(conversation.Groupid)?.Groupname,
                    ForwardedTo = null, // TODO: need to implement
                    ConversationUid = conversation.Conversationuid,
                    IsAgentReplied = conversation.Isagentreplied,
                    ConversationType = conversation.ConversationType,
                    Status = conversation.Status

                };

                if (agentId > 0)
                {
                    // Initialize connections list with agent connections
                    List<string> connectionIds = new List<string>();

                    if (!String.IsNullOrEmpty(user.Userconnectionid))
                        connectionIds.Add(user.Userconnectionid);

                    if (!String.IsNullOrEmpty(user.Mobileuserconnectionid))
                        connectionIds.Add(user.Mobileuserconnectionid);

                    // Add group admin connections
                    List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)conversation.Groupid)).ToList();
                    foreach (var groupAdminConnection in groupAdminConnectionFiltered)
                    {
                        if(!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                        if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                            connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                    }
                        

                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Notification, conversations);
                }
                else
                {
                    await _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.Notification, conversations);
                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.NotificationListener, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.NotificationListener + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
