using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.CommonRepository;
using ViewModels.UserManagment;
using Newtonsoft.Json;

namespace DataAccessLayer.ImplementRepository
{
    public class UserGroupMapperRepository : IGenericRepository<GroupUserMappingVM>
    {
        private converzaContext _context = null;
        public UserGroupMapperRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> DeleteRange(List<long> userIds)
        {
            List<Usergroupmapping> userGroupList = new List<Usergroupmapping>();
            var data = await ListWithFilter(x => userIds.Contains(x.Userid));
            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    Usergroupmapping userGroupMapping = new Usergroupmapping();

                    userGroupMapping.Userid = item.Userid;
                    userGroupMapping.Usergroupid = item.Usergroupid;

                    userGroupList.Add(userGroupMapping);
                }
            }
            _context.Usergroupmappings.RemoveRange(userGroupList);
            return await _context.SaveChangesAsync();
            
        }

        public Task<GroupUserMappingVM> FirstWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Insert(GroupUserMappingVM entity)
        {
            if (entity != null)
            {
                Usermaster usermaster = new Usermaster();
                usermaster.Username = entity.FirstName;
                usermaster.Password = CommonFunctions.CommonFunctions.MD5Hash(entity.Password);
                usermaster.Firstname = entity.FirstName;
                usermaster.Lastname = entity.LastName;
                usermaster.Contactno = entity.ContactNo;
                usermaster.Contactemail = entity.Email;
                usermaster.Contactno = entity.ContactNo;
                usermaster.Isactive = true;
                usermaster.Issuperadmin = false;
                usermaster.Ispasswordreset = false;

                _context.Usermasters.Add(usermaster);
                await _context.SaveChangesAsync();
                if (entity.RoleId > 0)
                {
                    Userrolemapping userrolemapping = new Userrolemapping();
                    userrolemapping.Userid = usermaster.Userid;
                    userrolemapping.Roleid = entity.RoleId ?? 0;

                    _context.Userrolemappings.Add(userrolemapping);
                    await _context.SaveChangesAsync();
                }

                if (entity.groupsList.Count() > 0)
                {
                    List<Usergroupmapping> userGroupList = new List<Usergroupmapping>();
                    foreach (var item in entity.groupsList)
                    {
                        Usergroupmapping usergroupmapping = new Usergroupmapping();
                        usergroupmapping.Userid = usermaster.Userid;
                        usergroupmapping.Usergroupid = item.GroupId;
                        usergroupmapping.Createddate = DateTime.Now;

                        userGroupList.Add(usergroupmapping);
                    }

                    _context.Usergroupmappings.AddRange(userGroupList);
                    await _context.SaveChangesAsync();

                }
                return 1;

            }
            else 
            {
                return 0;
            }
        }

        public async Task<int> InsertRange(IEnumerable<GroupUserMappingVM> entity)
        {
            List<Usergroupmapping> LstuserGroupMappings = new List<Usergroupmapping>();
            List<long> userIds = new List<long>();
            if (entity != null)
            {
                foreach (var item in entity)
                {
                    Usergroupmapping userGroupMapping = new Usergroupmapping();
                    userGroupMapping.Userid = item.UserId;
                    //userGroupMapping.Usergroupid = item.UserGroupId;
                    userGroupMapping.Createdby = 0;
                    userGroupMapping.Createddate = DateTime.Now;
                    LstuserGroupMappings.Add(userGroupMapping);
                }
                
                userIds = LstuserGroupMappings.Select(x => x.Userid).Distinct().ToList();
                await DeleteRange(userIds);
                _context.Usergroupmappings.AddRange(LstuserGroupMappings);
                return await _context.SaveChangesAsync();
              
            }
            else
            {
                return 0;
            }
        }

        public async Task<IEnumerable<GroupUserMappingVM>> List()
        {
            List<GroupUserMappingVM> userGroupList = new List<GroupUserMappingVM>();

            var data = (from u in _context.Usermasters
                     join  g in _context.Usergroupmappings on u.Userid equals g.Userid
                     into users
                     from um in users.DefaultIfEmpty()
                     select new
                     {
                         userId = u == null ? 0 : u.Userid,
                        //User= u == null ? null : u.Username,
                         FirstName = u == null ? null : u.Firstname,
                         LastName = u == null ? null : u.Lastname,
                         Email = u == null ? null : u.Contactemail,
                         ContactNo = u == null ? null : u.Contactno,
                         IsActive = u == null ? false : u.Isactive,
                         GroupId = um == null ? 0 : um.Usergroup.Usergroupid,
                         Group = um == null ? null : um.Usergroup.Groupname
                     }).ToList();

            var Assignedroles = (from u in _context.Usermasters
                     join g in _context.Userrolemappings on u.Userid equals g.Userid
                     into users
                     from rm in users.DefaultIfEmpty()
                     select new
                     {
                         UserId = u.Userid,
                         Role = rm == null ? null : rm.Role.Role,
                         RoleId = rm == null ? 0 : rm.Role.Roleid,
                     }).ToList();

            if (data.Count() > 0)
            {
                foreach (var item in data)
                {
                    GroupUserMappingVM User = new GroupUserMappingVM();
                    User.groupsList = new List<groups>();
                    User.UserId = item.userId;
                    User.FirstName = item.FirstName;
                    User.LastName = item.LastName;
                    User.Email = item.Email;
                    User.ContactNo = item.ContactNo;
                    User.IsActive = item.IsActive;
                    User.RoleId = Assignedroles.Where(x => x.UserId == item.userId).FirstOrDefault()?.RoleId;
                    User.RoleName = Assignedroles.Where(x => x.UserId == item.userId).FirstOrDefault()?.Role;

                    var groupsList = data.Where(c => c.userId == item.userId).ToList();
                    foreach (var item1 in groupsList)
                    {
                        groups group = new groups();
                        group.GroupId = item1.GroupId;
                        group.GroupName = item1.Group;
                        User.groupsList.Add(group);
                    }

                    if (userGroupList.Where(x => x.UserId == item.userId).Count() == 0)
                    {
                        userGroupList.Add(User);
                    }
                }

            }
           
            return userGroupList;
        }

        public async Task<List<GroupUserMappingVM>> ListWithFilter(object Id)
        {
            List<GroupUserMappingVM> userGroupList = new List<GroupUserMappingVM>();
            return userGroupList;
        }

        public async Task<int> Update(GroupUserMappingVM entity)
        {
            if (entity != null)
            {
                CommonFunctions.CommonFunctions.WriteRequestLog(JsonConvert.SerializeObject(entity), "Update User");
                List<Usergroupmapping> LstuserGroupMappings = new List<Usergroupmapping>();

                //user
                var user = await _context.Usermasters.Where(x => x.Userid == entity.UserId).FirstOrDefaultAsync();

                user.Firstname = !string.IsNullOrEmpty(entity.FirstName) ? entity.FirstName : user.Firstname;
                user.Lastname = !string.IsNullOrEmpty(entity.LastName) ? entity.LastName : user.Lastname;
                user.Isactive = entity.IsActive;
                user.Password = CommonFunctions.CommonFunctions.MD5Hash(entity.Password);

                _context.Usermasters.Update(user);

                //role
                var roles = await _context.Userrolemappings.Where(x => x.Userid == entity.UserId).FirstOrDefaultAsync();
                if(roles != null)
                _context.Userrolemappings.Remove(roles);

                Userrolemapping userrolemapping = new Userrolemapping();
                userrolemapping.Roleid = entity.RoleId > 0 ? (long)entity.RoleId : roles.Roleid;
                userrolemapping.Userid = entity.UserId;
                userrolemapping.Createdby = 0;
                userrolemapping.Createddate = DateTime.Now;
                _context.Userrolemappings.Add(userrolemapping);

                //group
                var groups = await _context.Usergroupmappings.Where(x => x.Userid == entity.UserId).ToListAsync();
                if (groups.Count() > 0)
                    _context.Usergroupmappings.RemoveRange(groups);

                foreach (var grp in entity.groupsList)
                {
                    Usergroupmapping userGroupMapping = new Usergroupmapping();
                    userGroupMapping.Userid = entity.UserId;
                    userGroupMapping.Usergroupid = grp.GroupId;
                    userGroupMapping.Createdby = 0;
                    userGroupMapping.Createddate = DateTime.Now;
                    LstuserGroupMappings.Add(userGroupMapping);
                }

                _context.Usergroupmappings.AddRange(LstuserGroupMappings);
                return await _context.SaveChangesAsync();
            }

            return 0;
        }

        public Task<int> UpdateRange(IEnumerable<GroupUserMappingVM> entity)
        {
            throw new NotImplementedException();
        }

        private async Task<IEnumerable<Usergroupmapping>> ListUserGroupsMapping()
        {
            return await _context.Usergroupmappings.AsNoTracking().Include(x => x.User).Include(x => x.Usergroup).ToListAsync();
        }

        private async Task<List<Usergroupmapping>> ListWithFilter(Expression<Func<Usergroupmapping, bool>> predicate)
        {
            return await _context.Usergroupmappings.Where(predicate).AsNoTracking().Include(x => x.User).Include(x => x.Usergroup).ToListAsync();
        }

    }
}
