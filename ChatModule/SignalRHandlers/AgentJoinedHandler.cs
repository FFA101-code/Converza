using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class AgentJoinedHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public AgentJoinedHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
        }

        public async Task AgentJoined(long agentId, int callerAppType, bool isReconnect = false)
        {
            try
            {
                WriteRequestLog("Agent Joined", "Agent Id: " + agentId + ", CallerAppType: " + callerAppType);

                Usermaster user = _dbOperations.GetUserMasterByUserId(agentId);

                if (!isReconnect)
                {
                    if (callerAppType == (int)CallerAppType.AdminPortal && !string.IsNullOrEmpty(user.Userconnectionid))
                    {
                        _chatHub.Clients.Client(user.Userconnectionid).SendAsync(ClientSideListeners.ForceLogoutListener, Messages.ForceLogout);
                        user.Userconnectionid = "";
                    }
                    else if ((callerAppType == (int)CallerAppType.AndroidAdmin || callerAppType == (int)CallerAppType.IOSAdmin) && !string.IsNullOrEmpty(user.Mobileuserconnectionid))
                    {
                        _chatHub.Clients.Client(user.Mobileuserconnectionid).SendAsync(ClientSideListeners.ForceLogoutListener, Messages.ForceLogout);
                        user.Mobileuserconnectionid = "";
                    }
                }

                if (callerAppType == (int)CallerAppType.AdminPortal)
                    user.Userconnectionid = _chatHub.Context.ConnectionId;
                else if (callerAppType == (int)CallerAppType.AndroidAdmin || callerAppType == (int)CallerAppType.IOSAdmin)
                    user.Mobileuserconnectionid = _chatHub.Context.ConnectionId;

                _dbOperations.UpdateUserMaster(user);

                await _commonHandler.Heartbeat();

                string token = _chatHub.Context.User.Identity.Name;

                Userrolemapping role = _dbOperations.GetUserRoleMappingByUserId(agentId);
                bool isSuperAdmin = _dbOperations.IsSuperAdmin(role.Roleid);
                bool isRestrictedAccess = _dbOperations.IsRestrictedAccess(role.Roleid);
                bool isGroupAdmin = _dbOperations.IsGroupAdmin(role.Roleid);
                List<Usergroup> userGroupMappingList = _dbOperations.GetUserGroupMappingListByUserId(agentId);
                int orgId = user.Organizationid;

                if (isSuperAdmin)
                {
                    // Super admin joined
                    SuperAdminJoined(agentId, callerAppType, orgId);
                }
                else if (isGroupAdmin && userGroupMappingList.Count > 0)
                {
                    // Group admin joined
                    GroupAdminJoined(agentId, userGroupMappingList, callerAppType, orgId);
                }
                else if (!isRestrictedAccess)
                {
                    // Standard agent joined
                    StandardAgentJoined(agentId, callerAppType, orgId);
                }

                _dbOperations.ResetFcmNotificationsCount(agentId);

            }
            catch (Exception exception)
            {
                WriteErrorLog(ServerSideListeners.AgentJoined, exception);
                _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.AgentJoined + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

        public async Task SuperAdminJoined(long agentId, int callerAppType, int orgId)
        {
            var orgSuperAdmins = ChatHub.GetSuperAdminConnections(orgId);
            SuperAdminConnection superAdminConnection = orgSuperAdmins.Where(x => x.AdminId == agentId).FirstOrDefault();
            if (superAdminConnection == null)
            {
                // Create new connection entry
                superAdminConnection = new SuperAdminConnection();
                superAdminConnection.AdminId = agentId;
                superAdminConnection.OrganizationId = orgId;
            }
            else
            {
                // Remove previous entry
                orgSuperAdmins.Remove(orgSuperAdmins.Where(note => note.AdminId == agentId).First());
            }

            if (callerAppType == (int)CallerAppType.AdminPortal)
                superAdminConnection.AdminConnectionId = _chatHub.Context.ConnectionId;
            else if (callerAppType == (int)CallerAppType.AndroidAdmin || callerAppType == (int)CallerAppType.IOSAdmin)
                superAdminConnection.AdminMobileConnectionId = _chatHub.Context.ConnectionId;

            // Add entry
            orgSuperAdmins.Add(superAdminConnection);

            List<string> userGroupNames = _dbOperations.GetUserGroupNames();
            if (userGroupNames.Count() > 0)
            {
                foreach (var userGroupName in userGroupNames)
                {
                    string tenantGroupName = $"{orgId}_{userGroupName}";
                    _chatHub.Groups.AddToGroupAsync(_chatHub.Context.ConnectionId, tenantGroupName);
                    WriteRequestLog(RequestLogMessages.AddAdminConnectionToGroup, string.Format( RequestLogMessages.GroupNameConnectionIdMapping, tenantGroupName, _chatHub.Context.ConnectionId));
                }
            }

        }

        public async Task GroupAdminJoined(long agentId, List<Usergroup> userGroupMappingList, int callerAppType, int orgId)
        {
            var orgGroupAdmins = ChatHub.GetGroupAdminConnections(orgId);
            GroupAdminConnection groupAdminConnection = orgGroupAdmins.Where(note => note.GroupAdminId == agentId).FirstOrDefault();
            if (groupAdminConnection == null)
            {
                groupAdminConnection = new GroupAdminConnection();
                groupAdminConnection.GroupIdList = new List<long>();
                groupAdminConnection.GroupAdminId = agentId;
                groupAdminConnection.OrganizationId = orgId;
            }
            else
            {
                orgGroupAdmins.Remove(orgGroupAdmins.Where(note => note.GroupAdminId == agentId).First());
            }

            if (callerAppType == (int)CallerAppType.AdminPortal)
                groupAdminConnection.GroupAdminConnectionId = _chatHub.Context.ConnectionId;
            else if (callerAppType == (int)CallerAppType.AndroidAdmin || callerAppType == (int)CallerAppType.IOSAdmin)
                groupAdminConnection.GroupAdminMobileConnectionId = _chatHub.Context.ConnectionId;

            foreach (Usergroup usergroup in userGroupMappingList)
            {
                groupAdminConnection.GroupIdList.Add(usergroup.Usergroupid);
                string tenantGroupName = $"{orgId}_{usergroup.Groupname}";
                _chatHub.Groups.AddToGroupAsync(_chatHub.Context.ConnectionId, tenantGroupName);

                WriteRequestLog(RequestLogMessages.AddAdminConnectionToGroup, string.Format(RequestLogMessages.GroupNameConnectionIdMapping, tenantGroupName, _chatHub.Context.ConnectionId));
            }

            orgGroupAdmins.Add(groupAdminConnection);
        }

        public async Task StandardAgentJoined(long agentId, int callerAppType, int orgId)
        {
            Usermaster user = _dbOperations.GetUserMasterByUserId(agentId);
            List<string> userGroupNames = _dbOperations.GetUserGroupNameMappingListByUserId(agentId);
            if (userGroupNames.Count() > 0)
            {
                foreach (string userGroupName in userGroupNames)
                {
                    string tenantGroupName = $"{orgId}_{userGroupName}";
                    _chatHub.Groups.AddToGroupAsync(_chatHub.Context.ConnectionId, tenantGroupName);
                    WriteRequestLog(RequestLogMessages.StandardAgentJoined, string.Format(RequestLogMessages.GroupNameConnectionIdMapping, tenantGroupName, _chatHub.Context.ConnectionId));
                }

                WriteRequestLog(RequestLogMessages.ConnectionIdAgainstUserId, string.Format(RequestLogMessages.UserIdConnectionIdMapping, _chatHub.Context.ConnectionId, agentId));
            }
        }

    }
}
