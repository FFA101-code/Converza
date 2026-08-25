using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class ConversationsCountRepository : IConversationsCountRepository
    {
        private converzaContext _context = null;
        public ConversationsCountRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<List<ConversationsCountVM>> ListWithFilter(object Id, bool isAdmin)
        {
            List<ConversationsCountVM> conversationList = new List<ConversationsCountVM>();

            if (!isAdmin)
            {
                // Get all role Ids list
                var roleIdsList = _context.Userrolemappings.Where(x => x.Userid == (long)Id).Select(x => x.Role.Roleid).ToList();

                // Check if restricted access or group access
                var restrictedAccess = _context.Roleactionmappings.Where(x => roleIdsList.Contains(x.Roleid)).Select(x => x.Accesslevel == 2 && x.Actionid == 1).FirstOrDefault();
                var groupAccess = _context.Roleactionmappings.Where(x => roleIdsList.Contains(x.Roleid)).Select(x => x.Accesslevel == 1 && x.Actionid == 1).FirstOrDefault();

                // Get all user group mappings
                var mappedgroups = await _context.Usergroupmappings.ToListAsync();

                // Get all groups ids
                var groupIds = mappedgroups.Where(x => x.Userid == (long)Id).Select(x => x.Usergroupid).ToList();

                // Select all conversation conversations
                var Conversations = await _context.Conversations.ToListAsync();

                // Select all conversations assigned to group or agent or all unassigned
                var data = Conversations.Where(x => groupIds.Contains((long)x.Groupid) || x.Agentid == (long)Id || (x.Groupid == 0 & x.Agentid == 0)).ToList();

                // Select conversation id field
                var conversationIds = data.Select(x => x.Conversationid).ToList();

                if (restrictedAccess) // Restricted Access
                {
                    Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id).ToList();
                }
                else if (groupAccess) // Group level Access
                {
                    Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) || x.Agentid == (long)Id).ToList();
                }
                else // Standard Agent Access
                {
                    if (Conversations.Where(x => conversationIds.Contains(x.Conversationid) && (x.Agentid == (long)Id && x.Isagentreplied)).ToList().Count > 0)
                    {
                        Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id || (x.Isagentreplied == false && x.Agentid == 0)).ToList();
                    }
                    else if (Conversations.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id).ToList().Count > 0)
                    {
                        Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id || x.Isagentreplied == false).ToList();
                    }
                    else
                    {
                        Conversations = Conversations.Where((x => conversationIds.Contains(x.Conversationid) && (x.Agentid == null || x.Agentid == 0))).ToList();
                    }
                }

                if (Conversations.Count > 0)
                {
                    conversationList.Add(new ConversationsCountVM
                    {
                        NewCount = Conversations.Where(x => (x.Status == 0 && groupIds.Contains((long)x.Groupid) && x.IsResolved == false) || (x.Status == 0 && x.Groupid == 0 && x.Agentid == 0 && x.IsResolved == false)).ToList().Count(),
                        AssignedCount = Conversations.Where(x => x.Status == 1 && x.Agentid == (long)Id && x.IsResolved==false).ToList().Count(), 
                        ResolvedCount = Conversations.Where(x => x.Status == 2 && x.IsResolved == true).ToList().Count(),
                        AllAssignedCount = Conversations.Where(x => groupIds.Contains((long)x.Groupid) && x.Status == 1 && x.IsResolved == false).ToList().Count(),
                    });

                }
            }
            else
            {
                var Conversations = _context.Conversations.ToList();
                if (Conversations.Count > 0)
                {
                    conversationList.Add(new ConversationsCountVM
                    {
                        NewCount = Conversations.Where(x => x.Status == 0).ToList().Count(),
                        AssignedCount = Conversations.Where(x => x.Status == 1 && x.Agentid == (long)Id).ToList().Count(),
                        ResolvedCount = Conversations.Where(x => x.Status == 2).ToList().Count(),
                        AllAssignedCount = Conversations.Where(x => x.Status == 1 && x.Agentid >0).ToList().Count(),
                    });

                }
            }

            return conversationList;
        }

    }
}
