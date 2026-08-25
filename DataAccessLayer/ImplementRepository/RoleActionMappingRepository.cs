using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DataAccessLayer.CommonRepository;
using ViewModels.UserManagment;

namespace DataAccessLayer.ImplementRepository
{
    public class RoleActionMappingRepository : IGenericRepository<PermissoinsVM>
    {
        private converzaContext _context = null;

        public RoleActionMappingRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            // TODO: Will check later
            throw new NotImplementedException();
        }

        public async Task<PermissoinsVM> FirstWithFilter(object Id)
        {
            PermissoinsVM objPermissoins = new PermissoinsVM();
            objPermissoins.ListPermissoins = new List<Permissoins>();

            try
            {
                if (Id == null ) 
                {
                    return await GetAllActions();
                }

                var data = await ListWithFilterByRoleId(x=> x.Roleid == (long)Id);
                if (data != null)
                {
                    objPermissoins.RoleId = data.Select(x => x.Role.Roleid).FirstOrDefault();
                    objPermissoins.Role = data.Select(x => x.Role.Role).FirstOrDefault();
                    objPermissoins.Description = data.Select(x => x.Role.Description).FirstOrDefault();

                    foreach (var item in data)
                    {
                        Permissoins action = new Permissoins();
                        action.childActions = new List<ChildActions>();
                        action.ActionId = item.Actionid;
                        action.Name = item.Action.Actionname;
                        action.Description = item.Action.Description;
                        action.AccesslevelCode = item.Accesslevel ?? 0;

                        var childActions = data.Where(x => x.Action.Parentactionid == item.Action.Actionid).ToList();
                        if (childActions.Count() > 0)
                        {
                            foreach (var item1 in childActions)
                            {
                                ChildActions childAction = new ChildActions();

                                childAction.ParentId = item1.Action.Parentactionid??0;
                                childAction.ActionId = item1.Actionid;
                                childAction.Name = item1.Action.Actionname;
                                childAction.Description = item1.Action.Description;
                                childAction.AccesslevelCode = item1.Accesslevel ?? 0;                                
                                action.childActions.Add(childAction);
                            }
                        }
                        if (item.Action.Parentactionid == null || item.Action.Parentactionid == 0)
                        {                           
                            objPermissoins.ListPermissoins.Add(action);
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }

            return objPermissoins;
        }

        public async Task<int> Insert(PermissoinsVM entity)
        {
            if (entity != null)
            {
                try
                {
                    Userrole userrole = new Userrole();
                    userrole.Role = entity.Role;
                    userrole.Description = entity.Description;
                    userrole.Isactive = true;
                    userrole.Createddate = DateTime.Now;

                    _context.Userroles.Add(userrole);
                    await _context.SaveChangesAsync();

                    List<Roleactionmapping> roleactionmappingsList = new List<Roleactionmapping>();
                    foreach (var item in entity.ListPermissoins)
                    {

                        Roleactionmapping roleactionmappings = new Roleactionmapping();
                        roleactionmappings.Roleid = userrole.Roleid;
                        roleactionmappings.Actionid = item.ActionId;
                        roleactionmappings.Accesslevel = item.AccesslevelCode;

                        roleactionmappingsList.Add(roleactionmappings);

                    }
                    _context.Roleactionmappings.AddRange(roleactionmappingsList);
                    await _context.SaveChangesAsync();

                    return 1;
                }
                catch (Exception ex)
                {
                    return 0;
                }
            }
            return 0;
        }

        public async Task<int> InsertRange(IEnumerable<PermissoinsVM> entity)
        {
            #region OLD CODE
            //var assignedActions = await ListWithFilter(x => x.Roleid == entity.FirstOrDefault().RoleId);
            //var actionIds = assignedActions.Select(s => s.Actionid).Distinct().ToList();
            //List<Roleactionmapping> roleActionMapping = new List<Roleactionmapping>();
            //if (entity != null)
            //{
            //    foreach (var item in entity)
            //    {
            //        //check not to add existing actions against role
            //        if (actionIds.Contains(item.ActionId))
            //            continue;
            //        Roleactionmapping permissoins = new Roleactionmapping();
            //        permissoins.Roleid = item.RoleId;
            //        permissoins.Actionid = item.ActionId;
            //        permissoins.Createdby = 0;
            //        permissoins.Createddate = DateTime.Now;
            //        roleActionMapping.Add(permissoins);
            //    }
            //    _context.Roleactionmappings.AddRange(roleActionMapping);
            //    return await _context.SaveChangesAsync();
            //}
            #endregion

            return 0;
        }

        public async Task<List<PermissoinsVM>> ListWithFilter(object Id)
        {
            List<PermissoinsVM> LstReturn = new List<PermissoinsVM>();
            //try
            //{
            //    var data = await ListWithFilter(x => x.Roleid == (long)Id);
            //    if (data.Count > 0)
            //    {
            //        foreach (var item in data)
            //        {
            //            PermissoinsVM permissoins = new PermissoinsVM();
            //            permissoins.childActions = new List<ChildActions>();
            //            permissoins.RoleId = item.Roleid;
            //            permissoins.ActionId = item.Actionid;
            //            permissoins.ActionParentId = item.Action.Parentactionid;
            //            permissoins.ActionName = item.Action.Actionname;
            //            permissoins.ActionDescription = item.Action.Description;
            //            var childActions = data.Where(x => x.Action.Parentactionid == item.Actionid).ToList();
            //            if (childActions.Count() > 0)
            //            {
            //                foreach (var item1 in childActions)
            //                {
            //                    ChildActions childAction = new ChildActions();
            //                    childAction.ActionParentId = item1.Action.Parentactionid;
            //                    childAction.ActionId = item1.Actionid;
            //                    childAction.ActionName = item1.Action.Actionname;
            //                    childAction.ActionDescription = item1.Action.Description;
            //                    childAction.ActionUrl = item1.Action.Actionurl;
            //                    permissoins.childActions.Add(childAction);
            //                }
            //            }
            //            if (item.Action.Parentactionid == null)
            //            {
            //                LstReturn.Add(permissoins);
            //            }

            //        }

            //    }
            //}
            //catch (Exception ex)
            //{

            //}
            return LstReturn;
        }

        public async Task<int> Update(PermissoinsVM entity)
        {
            if (entity != null)
            {
                try
                {
                    var existingRole = await  _context.Userroles.Where(x => x.Roleid == entity.RoleId).FirstOrDefaultAsync();

                    existingRole.Role =!string.IsNullOrEmpty(entity.Role)? entity.Role: existingRole.Role;
                    existingRole.Description = !string.IsNullOrEmpty(entity.Description) ? entity.Description : existingRole.Description;

                    _context.Userroles.Update(existingRole);                    

                    var mappedActions = await _context.Roleactionmappings.Where(x => x.Roleid == entity.RoleId).ToListAsync();
                    _context.Roleactionmappings.RemoveRange(mappedActions);
                    await _context.SaveChangesAsync();

                    List<Roleactionmapping> roleactionmappingsList = new List<Roleactionmapping>();
                    foreach (var item in entity.ListPermissoins)
                    {
                        Roleactionmapping roleactionmappings = new Roleactionmapping();
                        roleactionmappings.Roleid = entity.RoleId;
                        roleactionmappings.Actionid = item.ActionId;
                        roleactionmappings.Accesslevel = item.AccesslevelCode;
                        roleactionmappingsList.Add(roleactionmappings);
                    }

                    _context.Roleactionmappings.AddRange(roleactionmappingsList);
                    await _context.SaveChangesAsync();
                    return 1;
                }
                catch (Exception ex) 
                {
                    return 0;
                }
            }
            else 
            {
                return 0;
            }
            
        }

        public Task<int> UpdateRange(IEnumerable<PermissoinsVM> entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PermissoinsVM>> List()
        {
            throw new NotImplementedException();
        }

        private async Task<IEnumerable<Roleactionmapping>> ListOfRoleActionMapgings()
        {
            return await _context.Roleactionmappings.AsNoTracking().Include(x => x.Action).Include(x => x.Role).ToListAsync();
            
        }

        private async Task<List<Roleactionmapping>> ListWithFilterByRoleId(Expression<Func<Roleactionmapping, bool>> predicate)
        {
            return await _context.Roleactionmappings.Where(predicate).AsNoTracking().Include(x => x.Action).Include(x => x.Role).ToListAsync();
        }

        private async Task<PermissoinsVM> GetAllActions()
        {
            PermissoinsVM objPermissoins = new PermissoinsVM();
            objPermissoins.ListPermissoins = new List<Permissoins>();

            try
            {
                var data = await _context.Actions.ToListAsync();

                if (data != null)
                {
                    foreach (var item in data)
                    {
                        Permissoins action = new Permissoins();
                        action.childActions = new List<ChildActions>();
                        action.ActionId = item.Actionid;
                        action.Name = item.Actionname;
                        action.Description = item.Description;
                        action.AccesslevelCode = 0;
                        var childActions = data.Where(x => x.Parentactionid == item.Actionid).ToList();
                        if (childActions.Count() > 0)
                        {
                            foreach (var item1 in childActions)
                            {
                                ChildActions childAction = new ChildActions();

                                childAction.ParentId = item1.Parentactionid ?? 0;
                                childAction.ActionId = item1.Actionid;
                                childAction.Name = item1.Actionname;
                                childAction.Description = item1.Description;
                                childAction.AccesslevelCode = 0;

                                action.childActions.Add(childAction);
                            }
                        }

                        if (item.Parentactionid == null || item.Parentactionid == 0)
                        {
                            objPermissoins.ListPermissoins.Add(action);
                        }

                    }

                }
            }
            catch (Exception ex)
            {

            }

            return objPermissoins;
        }

    }
}
