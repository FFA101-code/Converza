using ChatModule.Hubs;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatModule.Services
{
    public class AutoAssignmentService
    {
        private readonly converzaContext _context;

        public AutoAssignmentService(converzaContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Attempts to auto-assign a conversation to the least-busy available agent.
        /// Returns the assigned agent's UserId, or 0 if no agent was available.
        /// </summary>
        public async Task<long> TryAutoAssign(long conversationId, int orgId, long? groupId)
        {
            // Check if auto-assignment is enabled for this org
            var config = await _context.AutoAssignmentConfigs
                .Where(x => x.Organizationid == orgId && x.IsEnabled)
                .FirstOrDefaultAsync();

            if (config == null) return 0;

            // If group specified, check if group has auto-assign enabled
            if (groupId.HasValue && groupId > 0)
            {
                var group = await _context.Usergroups
                    .Where(x => x.Usergroupid == groupId.Value && x.Organizationid == orgId)
                    .FirstOrDefaultAsync();

                if (group != null && !group.AutoAssignEnabled) return 0;
            }

            // Get list of candidate agents. Always filter by orgId explicitly: this also runs for the
            // chat widget and webhooks, where nobody is logged in and the tenant query filter is off.
            List<long> candidateAgentIds;
            if (groupId.HasValue && groupId > 0)
            {
                // Get active agents in this group
                var groupMemberIds = _context.Usergroupmappings
                    .Where(x => x.Usergroupid == groupId.Value)
                    .Select(x => x.Userid);
                candidateAgentIds = await _context.Usermasters
                    .Where(x => x.Organizationid == orgId && x.Isactive == true && groupMemberIds.Contains(x.Userid))
                    .Select(x => x.Userid)
                    .ToListAsync();
            }
            else
            {
                // Get all active agents in the org
                candidateAgentIds = await _context.Usermasters
                    .Where(x => x.Organizationid == orgId && x.Isactive == true)
                    .Select(x => x.Userid)
                    .ToListAsync();
            }

            if (!candidateAgentIds.Any()) return 0;

            // Filter to only online agents (those with active connections)
            var onlineAgentIds = new List<long>();
            var superAdminConnections = ChatHub.GetSuperAdminConnections(orgId);
            var groupAdminConnections = ChatHub.GetGroupAdminConnections(orgId);

            foreach (var agentId in candidateAgentIds)
            {
                bool isOnline = superAdminConnections.Any(x => x.AdminId == agentId &&
                    (!string.IsNullOrEmpty(x.AdminConnectionId) || !string.IsNullOrEmpty(x.AdminMobileConnectionId)));

                if (!isOnline)
                {
                    isOnline = groupAdminConnections.Any(x => x.GroupAdminId == agentId &&
                        (!string.IsNullOrEmpty(x.GroupAdminConnectionId) || !string.IsNullOrEmpty(x.GroupAdminMobileConnectionId)));
                }

                if (!isOnline)
                {
                    // Check if user has an active connection id
                    var user = await _context.Usermasters
                        .Where(x => x.Userid == agentId)
                        .FirstOrDefaultAsync();

                    if (user != null && (!string.IsNullOrEmpty(user.Userconnectionid) || !string.IsNullOrEmpty(user.Mobileuserconnectionid)))
                        isOnline = true;
                }

                if (isOnline) onlineAgentIds.Add(agentId);
            }

            if (!onlineAgentIds.Any()) return 0;

            // Count active (non-resolved) conversations per online agent
            var agentLoads = new Dictionary<long, int>();
            foreach (var agentId in onlineAgentIds)
            {
                int activeChats = await _context.Conversations
                    .Where(x => x.Agentid == agentId && (x.IsResolved == false || x.IsResolved == null))
                    .CountAsync();

                // Skip if at max capacity
                if (config.MaxChatsPerAgent > 0 && activeChats >= config.MaxChatsPerAgent)
                    continue;

                agentLoads[agentId] = activeChats;
            }

            if (!agentLoads.Any()) return 0;

            // Pick the least-busy agent
            long selectedAgentId = agentLoads.OrderBy(x => x.Value).First().Key;

            // Assign the conversation
            var conversation = await _context.Conversations
                .Where(x => x.Conversationid == conversationId)
                .FirstOrDefaultAsync();

            if (conversation != null)
            {
                conversation.Agentid = selectedAgentId;
                conversation.Status = 1; // Assigned
                _context.Conversations.Update(conversation);
                await _context.SaveChangesAsync();
            }

            return selectedAgentId;
        }
    }
}
