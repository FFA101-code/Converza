using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ViewModels.UserManagment;

namespace DataAccessLayer.ImplementRepository
{
    public class UserRoleActionPermissionRepository : IGenericRepository<AgentWiseRoleActionPermissonsVM>
    { 
        private converzaContext _context = null;
        public UserRoleActionPermissionRepository(converzaContext _context)
        {
            this._context = _context;

        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public Task<AgentWiseRoleActionPermissonsVM> FirstWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> Insert(AgentWiseRoleActionPermissonsVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> InsertRange(IEnumerable<AgentWiseRoleActionPermissonsVM> entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<AgentWiseRoleActionPermissonsVM>> List()
        {
            throw new NotImplementedException();
        }

        public async Task<List<AgentWiseRoleActionPermissonsVM>> ListWithFilter(object Id)
        {
            List<AgentWiseRoleActionPermissonsVM> ObjResult = new List<AgentWiseRoleActionPermissonsVM>();
            try
            {
                var data = await GetById(x => x.Userid ==(long)Id);
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        AgentWiseRoleActionPermissonsVM Obj = new AgentWiseRoleActionPermissonsVM();
                        Obj.RoleId = item.Roleid;
                        Obj.RoleName = item.Role.Role;
                        Obj.ListPermissions = new List<Permissions>();
                        foreach (var items in item.Role.Roleactionmappings)
                        {
                            Obj.ListPermissions.Add(new Permissions
                            {
                                AccessLevelCode = items.Accesslevel,
                                AccessLevel = items.Accesslevel == 0 ? "GlobalAccess" : items.Accesslevel == 1 ? "GroupAccess" : items.Accesslevel == 2 ? "RestrictedAccess": "Group (Restricted)",
                                ActionId = items.Actionid
                            });

                        }

                        ObjResult.Add(Obj);
                    }
                }

            }
            catch (Exception ex)
            {
                return null;
            }

            return ObjResult;
        }

        public Task<int> Update(AgentWiseRoleActionPermissonsVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateRange(IEnumerable<AgentWiseRoleActionPermissonsVM> entity)
        {
            throw new NotImplementedException();
        }

        private async Task<List<Userrolemapping>> GetById(Expression<Func<Userrolemapping, bool>> predicate)
        {
            return await _context.Userrolemappings.Where(predicate).AsNoTracking().Include(x => x.User).Include(x => x.Role).ThenInclude(x => x.Roleactionmappings).ToListAsync();
        }
    }
}
