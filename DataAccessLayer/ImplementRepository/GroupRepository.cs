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
    public class GroupRepository : IGenericRepository<UserGroupVM>
    {
        private converzaContext _context = null;
        public GroupRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<int> Delete(object Id)
        {
            var existing = _context.Usergroups.Find(Id);
            _context.Remove(existing);
            return await _context.SaveChangesAsync();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<UserGroupVM> FirstWithFilter(object Id)
        {
            UserGroupVM ObjReturn = new UserGroupVM();
            var respone = await _context.Usergroups.Where(x => x.Usergroupid == (long)Id).FirstOrDefaultAsync();
            if (respone != null)
            {
                ObjReturn.GroupId = respone.Usergroupid;
                ObjReturn.GroupName = respone.Groupname;
                ObjReturn.Description = respone.Description;
                ObjReturn.IsActive = respone.Isactive;
                ObjReturn.CreatedBy = respone.Createdby;
                ObjReturn.CreatedDate = respone.Createddate;
                ObjReturn.UpdateBy = respone.Updateby;
                ObjReturn.UpdateDate = respone.Updatedate;

            }

            return ObjReturn;
        }

        public async Task<int> Insert(UserGroupVM entity)
        {
            Usergroup UserGroup = new Usergroup();

            UserGroup.Groupname = entity.GroupName;
            UserGroup.Description = entity.Description;
            UserGroup.Isactive = entity.IsActive;
            UserGroup.Createdby = 0;
            UserGroup.Createddate = DateTime.Now;
            _context.Add(UserGroup);
            await _context.SaveChangesAsync();

            return (int)UserGroup.Usergroupid;
        }

        public Task<int> InsertRange(IEnumerable<UserGroupVM> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserGroupVM>> List()
        {
            List<UserGroupVM> lstReturn = new List<UserGroupVM>();
            var response =  await _context.Usergroups.ToListAsync();

            foreach (var item in response)
            {
                UserGroupVM objUserGroupVM = new UserGroupVM();
                objUserGroupVM.GroupId = item.Usergroupid;
                objUserGroupVM.GroupName = item.Groupname;
                objUserGroupVM.Description = item.Description;
                objUserGroupVM.IsActive = item.Isactive;
                objUserGroupVM.CreatedBy = item.Createdby;
                objUserGroupVM.CreatedDate = item.Createddate;
                objUserGroupVM.UpdateBy = item.Updateby;
                objUserGroupVM.UpdateDate = item.Updatedate;
                lstReturn.Add(objUserGroupVM);
            }

            return lstReturn;
        }

        public Task<List<UserGroupVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(UserGroupVM entity)
        {
            var response = await _context.Usergroups.Where(x => x.Usergroupid == entity.GroupId).FirstOrDefaultAsync();
            if (response != null)
            {
                response.Groupname = entity.GroupName;
                response.Description = entity.Description;
                response.Isactive = entity.IsActive;
                response.Updateby = 0;
                response.Updatedate = DateTime.Now;

                _context.Usergroups.Update(response);
                return await _context.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        public Task<int> UpdateRange(IEnumerable<UserGroupVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
