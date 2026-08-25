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
    public class IndicateTypingHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public IndicateTypingHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context); 
        }

        public async Task IndicateTyping(IndicateTyping model)
        {
            try
            {
                //CommonFunctions.WriteRequestLog(RequestLogMessages.IndicateTyping, JsonConvert.SerializeObject(model)); // Request Logging

                List<string> connectionIds = new List<string>();
                Conversation conversation = _dbOperations.GetConversation(model.conversationUId);

                if (conversation != null)
                {
                    int orgId = conversation.Organizationid;

                    // Add customer connection

                    Customer customer = _dbOperations.GetCustomer(conversation.Customerid);

                    if (model.CallerAppType != (int)CallerAppType.Widget && !string.IsNullOrEmpty(customer.Connectionid))
                    {
                        connectionIds.Add(customer.Connectionid);
                    }
                    else if (model.CallerAppType != (int)CallerAppType.AndriodCustomer && model.CallerAppType != (int)CallerAppType.IOSCustomer && !string.IsNullOrEmpty(customer.Mobileconnectionid))
                    {
                        connectionIds.Add(customer.Mobileconnectionid);
                    }

                    //CommonFunctions.WriteRequestLog(RequestLogMessages.IndicateTypingCustomerConnectionId, JsonConvert.SerializeObject(_customer.Connectionid)); // Request Logging

                    // Add agent connection if not empty
                    if (conversation.Agentid != null && conversation.Agentid > 0) // assigned to agent directly
                    {
                        Usermaster agent = _dbOperations.GetUserMasterByUserId(conversation.Agentid);

                        if (agent.Userid == model.Id)
                        {
                            if (model.CallerAppType != (int)CallerAppType.AdminPortal && !string.IsNullOrEmpty(agent.Userconnectionid))
                            {
                                connectionIds.Add(agent.Userconnectionid);
                            }
                            else if (model.CallerAppType != (int)CallerAppType.AndroidAdmin && model.CallerAppType != (int)CallerAppType.IOSAdmin && !string.IsNullOrEmpty(agent.Mobileuserconnectionid))
                            {
                                connectionIds.Add(agent.Mobileuserconnectionid);
                            }
                        }
                        else
                        {
                            if (!String.IsNullOrEmpty(agent.Userconnectionid))
                                connectionIds.Add(agent.Userconnectionid);

                            if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                connectionIds.Add(agent.Mobileuserconnectionid);
                        }
                    }
                    else if (conversation.Groupid != null && conversation.Groupid > 0) // group level agents
                    {
                        // Not the most efficient way of doing it but have to live with it for the time being
                        // Code to add send notificaiton to all agents of particular group goes here
                        List<long> groupAgentIds = _dbOperations.GetGroupAgentsByGroupId(conversation.Groupid);

                        foreach(long groupAgentId in groupAgentIds)
                        {
                            Usermaster agent = _dbOperations.GetUserMasterByUserId(groupAgentId);
                            Userrolemapping role = _dbOperations.GetUserRoleMappingByUserId(agent.Userid);
                            bool isRestrictedAccess = _dbOperations.IsRestrictedAccess(role.Roleid);

                            if (agent.Userid == model.Id)
                            {
                                if (model.CallerAppType != (int)CallerAppType.AdminPortal && !string.IsNullOrEmpty(agent.Userconnectionid))
                                {
                                    connectionIds.Add(agent.Userconnectionid);
                                }
                                else if (model.CallerAppType != (int)CallerAppType.AndroidAdmin && model.CallerAppType != (int)CallerAppType.IOSAdmin && !string.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                {
                                    connectionIds.Add(agent.Mobileuserconnectionid);
                                }
                            }
                            else
                            {
                                if (!String.IsNullOrEmpty(agent.Userconnectionid))
                                    connectionIds.Add(agent.Userconnectionid);

                                if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                    connectionIds.Add(agent.Mobileuserconnectionid);
                            }
                        }
                    }

                    // Add super admin connections
                    foreach (SuperAdminConnection superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                    {
                        if (superAdminConnection.AdminId == model.Id)
                        {
                            if (model.CallerAppType != (int)CallerAppType.AdminPortal && !string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                            {
                                connectionIds.Add(superAdminConnection.AdminConnectionId);
                            }
                            else if (model.CallerAppType != (int)CallerAppType.AndroidAdmin && model.CallerAppType != (int)CallerAppType.IOSAdmin && !string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                            {
                                connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                                connectionIds.Add(superAdminConnection.AdminConnectionId);

                            if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                                connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                        }
                    }

                    // Add group admin connections
                    List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId);
                    if (conversation.Groupid != null && conversation.Groupid > 0)
                    {
                        groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)conversation.Groupid)).ToList();
                    }

                    foreach (GroupAdminConnection groupAdminConnection in groupAdminConnectionFiltered)
                    {
                        if (groupAdminConnection.GroupAdminId == model.Id)
                        {
                            if (model.CallerAppType != (int)CallerAppType.AdminPortal && !string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                            {
                                connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);
                            }
                            else if (model.CallerAppType != (int)CallerAppType.AndroidAdmin && model.CallerAppType != (int)CallerAppType.IOSAdmin && !string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                            {
                                connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                            if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                                connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                        }
                    }

                    IndicateTyping ObjIndicateTyping = new IndicateTyping();
                    ObjIndicateTyping.conversationUId = model.conversationUId;
                    ObjIndicateTyping.Name = model.Name;
                    ObjIndicateTyping.Id = model.Id;
                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.TypingIndicatorListener, ObjIndicateTyping);
                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.IndicateTyping, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.IndicateTyping + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
