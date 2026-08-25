using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.UserManagment;

namespace DataAccessLayer.ImplementRepository
{
    public class GroupAgentsRepository : IGroupAgentsRepository
    {
        private converzaContext _context = null;
        public GroupAgentsRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<List<GroupAgentsVM>> ListWithFilter(long groupId)
        {
            List<GroupAgentsVM> groupAgentsList = new List<GroupAgentsVM>();
            var agentsList = await _context.Usergroupmappings.Where(x => x.Usergroupid == (long)groupId).Select(x=> x.User).ToListAsync();
            if (agentsList != null) 
            {
                foreach (var item in agentsList)
                {
                    GroupAgentsVM groupAgents = new GroupAgentsVM();
                    groupAgents.AgentId = item.Userid;
                    groupAgents.FirstName = item.Firstname;
                    groupAgents.LastName = item.Lastname;

                    groupAgentsList.Add(groupAgents);
                }
                return groupAgentsList;
            }
            
            return groupAgentsList;
        }

        public async Task<List<GroupAgentsVM>> ListWithFilter(long groupId, long userId)
        {
            // Get user role against userId
            var callerRole = _context.Userrolemappings.Where(x => x.Userid == userId).FirstOrDefault();
            var callerGroup = _context.Usergroupmappings.Where(x => x.Userid == userId && x.Usergroupid == groupId).FirstOrDefault();

            bool isCallerSameGroup = callerGroup != null ? true : false;
            bool isCallerSuperAdmin = _context.Roleactionmappings.Where(x => x.Roleid == callerRole.Roleid).Select(x => x.Accesslevel == 0).FirstOrDefault();
            bool isCallerGroupAdmin = _context.Roleactionmappings.Where(x => x.Roleid == callerRole.Roleid).Select(x => x.Accesslevel == 1 && x.Actionid == 1).FirstOrDefault();

            List<GroupAgentsVM> groupAgentsList = new List<GroupAgentsVM>();
            var agentsList = await _context.Usergroupmappings.Where(x => x.Usergroupid == groupId).Select(x => x.User).ToListAsync();
            if (agentsList != null)
            {
                foreach (var item in agentsList)
                {
                    GroupAgentsVM groupAgent = new GroupAgentsVM();
                    groupAgent.AgentId = item.Userid;
                    groupAgent.FirstName = item.Firstname;
                    groupAgent.LastName = item.Lastname;

                    if(isCallerSuperAdmin)
                    {
                        groupAgentsList.Add(groupAgent);
                    }
                    else if(isCallerGroupAdmin)
                    {
                        if(isCallerSameGroup)
                        {
                            groupAgentsList.Add(groupAgent);
                        }
                        else
                        {
                            var memberRole = _context.Userrolemappings.Where(x => x.Userid == item.Userid).FirstOrDefault();
                            bool isMemberSuperAdmin = _context.Roleactionmappings.Where(x => x.Roleid == memberRole.Roleid).Select(x => x.Accesslevel == 0).FirstOrDefault();
                            bool isMemberGroupAdmin = _context.Roleactionmappings.Where(x => x.Roleid == memberRole.Roleid).Select(x => x.Accesslevel == 1 && x.Actionid == 1).FirstOrDefault();

                            if(isMemberSuperAdmin)
                            {
                                groupAgentsList.Add(groupAgent);
                            }
                            else if(isMemberGroupAdmin)
                            {
                                groupAgentsList.Add(groupAgent);
                            }
                        }
                    }
                }
                return groupAgentsList;
            }

            return groupAgentsList;
        }

    }
}
