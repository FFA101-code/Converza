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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewModels.Common;

namespace ChatModule.SignalRHandlers
{
    public class CommonHandler
    {
        private DbOperations _dbOperations;
        private readonly converzaContext _context;
        private readonly ChatHub _chatHub;

        public CommonHandler(ChatHub chatHub, converzaContext context)
        {
            _chatHub = chatHub;
            _dbOperations = new DbOperations(context);
            _context = context;
        }

        public async Task<long> SaveConversation(string content, long? userId, long? senderId,
                                  long groupId, string source, bool isResolved,
                                  string conversationUId,
                                  string pageId, string pageName, string conversationType, string timeZone, string Caption)
        {
            long conversationId = 0;

            try
            {
                Conversation conversation = new Conversation();
                conversation.Content = Regex.Replace(content, @"(?i)<(?!img|a|/a|/img).*?>", string.Empty);
                conversation.Agentid = userId;
                conversation.Groupid = groupId;
                conversation.Customerid = senderId;
                conversation.Conversationuid = conversationUId;
                conversation.Timestamp = DateTime.Now.ToUniversalTime();
                conversation.Source = source;
                conversation.IsResolved = isResolved;
                conversation.PageId = pageId;
                conversation.PageName = pageName;
                conversation.ConversationType = conversationType;
                conversation.Timezone = timeZone;
                conversation.IsSeen = false;
                conversation.Caption = Caption;

                _dbOperations.AddConversation(conversation);
                conversationId = conversation.Conversationid;

                CommonFunctions.WriteRequestLog(ServerSideListeners.NewChat, "Conversation created with id: " + conversationId);

            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ExceptionMessages.SaveConversation, exception);
            }
            return conversationId;
        }

        public async Task<bool> UpdateConversation(string conversationUid, string message, long agentId, long groupId, string conversationType, string Caption)
        {
            bool success = false;
            try
            {
                Conversation conversation = _dbOperations.GetConversation(conversationUid);

                //update conversation
                conversation.Agentid = (conversation.Agentid == null || conversation.Agentid == 0) ? agentId : conversation.Agentid;
                conversation.Content = message;
                conversation.Timestamp = DateTime.Now.ToUniversalTime();
                conversation.Isagentreplied = true;
                conversation.ConversationType = conversationType;
                conversation.Replycount++;
                conversation.Status = (int)CommonFunctions.ConversationStatus.Assigned;
                conversation.IsSeen = false;
                conversation.Caption = Caption;

                success = _dbOperations.UpdateConversation(conversation) > 1;

                Conversation chats = _dbOperations.GetConversation(conversation.Conversationid);

                MessageViewModel conversations = new MessageViewModel();
                conversations.FromUserId = chats.Agentid;
                conversations.GroupId = chats.Groupid;
                conversations.ConversationId = chats.Conversationid;
                conversations.Content = chats.Content;
                conversations.Timestamp = Convert.ToDateTime(chats.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")); //chats.Timestamp,
                conversations.CustomerName = _dbOperations.GetCustomer(chats.Customerid)?.Fullname;
                conversations.Sender = _dbOperations.GetUserMasterByUserId(chats.Agentid)?.Username;
                conversations.Source = chats.Source;
                conversations.GroupName = _dbOperations.GetUserGroup(chats.Groupid)?.Groupname;
                conversations.ForwardedTo = null; // TODOl: Need to implement
                conversations.ConversationUid = chats.Conversationuid;
                conversations.IsAgentReplied = chats.Isagentreplied;
                conversations.ConversationType = chats.ConversationType;
                conversations.Status = chats.Status;
                conversations.Caption = chats.Caption;

                if (conversation.Isagentreplied)
                {
                    Usermaster agent = _dbOperations.GetUserMasterByUserId(conversation.Agentid);

                    if(agent != null)
                    {
                        int orgId = conversation.Organizationid;

                        // Initialize connections list with user agent connection
                        List<string> connectionIds = new List<string>();

                        if (!String.IsNullOrEmpty(agent.Userconnectionid))
                            connectionIds.Add(agent.Userconnectionid);

                        if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                            connectionIds.Add(agent.Mobileuserconnectionid);

                        // Add super admin connections
                        foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                        {
                            if(!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                                connectionIds.Add(superAdminConnection.AdminConnectionId);

                            if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                                connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                        }

                        // Add group admin connections
                        var groupAdminConnectionsFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains(groupId)).ToList();
                        foreach (var groupAdminConnection in groupAdminConnectionsFiltered)
                        {
                            if(!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                            if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                        }
                            
                        await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Notification, conversations);

                        CommonFunctions.WriteRequestLog("Notification send", string.Format(RequestLogMessages.NotificationSentToConnectionIds, string.Join(",", connectionIds)));

                        EngageListener engageListener = new EngageListener
                        {
                            UserId = agent.Userid,
                            AgentName = agent.Firstname,
                            CustomerId = conversation.Customerid ?? 0,
                            ConversationUId = conversation.Conversationuid
                        };

                        if (conversation.Replycount == 1)
                        {
                            var agentList = _dbOperations.GetUserMasterAll();
                            List<string> EngageconnectionIds = new List<string>();

                            if (agentList.Count > 0)
                            {
                                // Add agent connections
                                foreach (var ag in agentList)
                                {
                                    if(!string.IsNullOrEmpty(ag.Userconnectionid))
                                        EngageconnectionIds.Add(ag.Userconnectionid);

                                    if(!string.IsNullOrEmpty(ag.Mobileuserconnectionid))
                                        EngageconnectionIds.Add(ag.Mobileuserconnectionid);
                                }
                            }

                            // TODO: Remove commented code
                            //var groupName = _context.Channels.Where(x => x.Channelid.ToString() == "8982e973-b7cb-4a7e-a216-19fe025a3a70").Select(x => x.Group.Groupname).FirstOrDefault();

                            //var groupName = (from c in _context.Channels
                            //                 join g in _context.Usergroups on c.Groupid equals g.Usergroupid
                            //                 where c.Channelid == "8982e973-b7cb-4a7e-a216-19fe025a3a70"
                            //                 select g.Groupname).FirstOrDefault();
                            //string groupName = _dbOperations.GetUserGroup(conversation.Groupid).Groupname;
                            //var groupName = (from c in _context.Channels
                            //                 join g in _context.Usergroups on c.Groupid equals g.Usergroupid
                            //                 where c.Groupid ==conversation.Groupid
                            //                 select g.Groupname).FirstOrDefault();
                            //await Clients.Groups(groupName).SendAsync(Listeners.Engage, engageListener);

                            await _chatHub.Clients.Clients(EngageconnectionIds).SendAsync(ClientSideListeners.Engage, engageListener);
                        }
                    }

                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ExceptionMessages.UpdateConversaion, exception);
            }

            return success;
        }

        public async Task<long> SaveConversationDetails(long customerId, long userId, string conversationId, string content,
                                             bool isFromWidget, int triggerEvent, long groupId,
                                             string documentOrignalName, string documentName, string documentType, string icon, string timeZone, string caption, string tempChatId, string type, bool sendToCustomer)
        {


            try
            {
                if (conversationId != null)
                {
                    Conversationdetail conversationdetail = new Conversationdetail();
                    conversationdetail.Content = Regex.Replace(content, @"(?i)<(?!img|a|/a|/img).*?>", string.Empty); // TODO: Move regex to a reusable place
                    conversationdetail.Fromuserid = customerId;
                    conversationdetail.Touserid = userId;
                    conversationdetail.Conversationid = conversationId;
                    conversationdetail.Timestamp = DateTime.Now.ToUniversalTime();
                    conversationdetail.Isfromwidget = isFromWidget;
                    conversationdetail.Tiggerevent = triggerEvent;
                    conversationdetail.Groupid = groupId;
                    conversationdetail.Type = type;
                    conversationdetail.Documentorignalname = documentOrignalName;
                    conversationdetail.Documentname = documentName;
                    conversationdetail.DocumentType = documentType;
                    conversationdetail.Icon = icon;
                    conversationdetail.Timezone = timeZone;
                    conversationdetail.IsSeen = (type == ConversationTypes.System) ? true : false;
                    conversationdetail.Caption = caption;
                    conversationdetail.TempChatId = tempChatId ?? "";
                    conversationdetail.Sendtocustomer = sendToCustomer;

                    CommonFunctions.WriteRequestLog(RequestLogMessages.SaveMessage, JsonConvert.SerializeObject(conversationdetail)); // Request Logging

                    // TODO: Remove this db context reference from here
                    _context.Conversationdetails.Add(conversationdetail);
                    await _context.SaveChangesAsync();

                    return conversationdetail.Id;
                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ExceptionMessages.SaveMessage, exception);
            }
            return 0;
        }

        public async Task Heartbeat()
        {
            //CommonFunctions.WriteRequestLog(RequestLogMessages.HeartBeat, ""); // Request Logging

            //Random rnd = new Random((int)DateTime.Now.Ticks);

            //var heartbeat = Context.Features.Get<IConnectionHeartbeatFeature>();

            //heartbeat.OnHeartbeat(state => {
            //    //CommonFunctions.WriteRequestLog("OnHeartbeat", "connected");
            //    if (rnd.Next(0, 100) >= 10)
            //        return;
            //    //(HttpContext context, string connectionId) = ((HttpContext,string))state;
            //},
            //(Context.ConnectionId));
        }

    }
}
