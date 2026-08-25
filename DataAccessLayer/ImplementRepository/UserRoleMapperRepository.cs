using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ViewModels.UserManagment;
using DataAccessLayer.CommonRepository;

namespace DataAccessLayer.ImplementRepository
{
    public class UserRoleMapperRepository : IGenericRepository<UserRoleMappingVM>
    {
        private converzaContext _context = null;
        public UserRoleMapperRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> DeleteRange(List<long> userIds)
        {
            List<Userrolemapping> UserRoleMappingList = new List<Userrolemapping>();
            var data = await _context.Userrolemappings.Where(x => userIds.Contains(x.Userid)).ToListAsync();
            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    Userrolemapping userRoleMapping = new Userrolemapping();

                    userRoleMapping.Userid = item.Userid;
                    userRoleMapping.Roleid = item.Roleid;

                    UserRoleMappingList.Add(userRoleMapping);
                }
            }

            _context.RemoveRange(UserRoleMappingList);
            return await _context.SaveChangesAsync();

        }

        public  Task<UserRoleMappingVM> FirstWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> Insert(UserRoleMappingVM entity)
        {
            throw new NotImplementedException();
        }

        public async Task<int> InsertRange(IEnumerable<UserRoleMappingVM> entity)
        {
            List<Userrolemapping> LstUserRoleMappingVM = new List<Userrolemapping>();
            List<long> userIds = new List<long>();
            if (entity != null)
            {
                foreach (var item in entity)
                {
                    Userrolemapping ObjUserRoleMapping = new Userrolemapping();
                    //ObjUserRoleMapping.Userid = item.UserId;
                    ObjUserRoleMapping.Roleid = item.RoleId;

                    ObjUserRoleMapping.Createdby =0;
                    ObjUserRoleMapping.Createddate = DateTime.Now;
                    LstUserRoleMappingVM.Add(ObjUserRoleMapping);
                }
                userIds = LstUserRoleMappingVM.Select(x => x.Userid).Distinct().ToList();
                await DeleteRange(userIds);

                _context.Userrolemappings.AddRange(LstUserRoleMappingVM);
                return await  _context.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        //this is fixed
        public async Task<IEnumerable<UserRoleMappingVM>> List()
        {
            var data = (from r in _context.Userroles
                        join um in _context.Userrolemappings on r.Roleid equals um.Roleid
                        into roles
                        from um in roles.DefaultIfEmpty()
                        select new
                        {
                            Role = r.Role,
                            RoleId = r.Roleid,
                            IsActive = r.Isactive,
                            User = um == null ? null : um.User.Username,
                            UserId = um == null ? 0 : um.User.Userid,

                        }).ToList();

            List<UserRoleMappingVM> LstRetuen = new List<UserRoleMappingVM>();

            if (data != null)
            {
                foreach (var item in data)
                {
                    UserRoleMappingVM ObjUserRoleMappingVM = new UserRoleMappingVM();
                    ObjUserRoleMappingVM.ListmappedUsers = new List<MappedUsers>();

                    ObjUserRoleMappingVM.RoleId = item.RoleId;
                    ObjUserRoleMappingVM.RoleName = item.Role;
                    var child = data.Where(x => x.RoleId == item.RoleId).ToList();

                    if (child.Count() > 0)
                    {
                        foreach (var item1 in child)
                        {
                            if (LstRetuen.Where(x => x.RoleName == item1.Role).Count() == 0 && item1.User!=null)
                            {
                                MappedUsers objUsers = new MappedUsers();
                                objUsers.UserId = item1.UserId;
                                objUsers.UserName = item1.User;
                                ObjUserRoleMappingVM.ListmappedUsers.Add(objUsers);
                            }
                        }
                        if (LstRetuen.Where(x => x.RoleName == item.Role).Count() == 0)
                        {
                            LstRetuen.Add(ObjUserRoleMappingVM);
                        }
                    }
                }
            }

            return LstRetuen;

        }

        public Task<int> Update(UserRoleMappingVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateRange(IEnumerable<UserRoleMappingVM> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserRoleMappingVM>> ListWithFilter(object Id)
        {
            List<UserRoleMappingVM> LstRetuen = new List<UserRoleMappingVM>();

            var data = await ListWithFilter(x => x.Userid ==(long)Id);
            if (data != null)
            {
                foreach (var item in data)
                {
                    UserRoleMappingVM ObjUserRoleMappingVM = new UserRoleMappingVM();
                    //ObjUserRoleMappingVM.UserId = item.Userid;
                    //ObjUserRoleMappingVM.RoleId = item.Roleid;
                    //ObjUserRoleMappingVM.UserName = item.User.Firstname + " " + item.User.Lastname;
                    //ObjUserRoleMappingVM.RoleName = item.Role.Role;
                    //ObjUserRoleMappingVM.CreatedBy = item.Createdby;
                    //ObjUserRoleMappingVM.CreatedDate = item.Createddate;
                    //ObjUserRoleMappingVM.UpdateBy = item.Updateby;
                    //ObjUserRoleMappingVM.UpdateDate = item.Updatedate;
                    LstRetuen.Add(ObjUserRoleMappingVM);
                }
            }
            return LstRetuen;
        }


        private async Task<List<Userrolemapping>> ListWithFilter(Expression<Func<Userrolemapping, bool>> predicate)
        {
            return await _context.Userrolemappings.Where(predicate).AsNoTracking().Include(x => x.User).Include(x => x.Role).ThenInclude(x => x.Roleactionmappings).ToListAsync();
        }
    }
}
