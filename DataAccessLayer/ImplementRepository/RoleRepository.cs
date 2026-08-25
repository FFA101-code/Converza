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
    public class RoleRepository : IGenericRepository<UserRoleVM>
    {
        private converzaContext _context = null;
        public RoleRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<int> Delete(object Id)
        {
            var existing=  _context.Userroles.Find(Id);
            _context.Remove(existing);
            return await _context.SaveChangesAsync();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<UserRoleVM> FirstWithFilter(object Id)
        {
            UserRoleVM ObjReturn = new UserRoleVM();
            
            var response =  await  _context.Userroles.Where(x=>x.Roleid==(long)Id).FirstOrDefaultAsync();
            if (response != null)
            {
                ObjReturn.RoleId = response.Roleid;
                ObjReturn.Role = response.Role;
                ObjReturn.Description = response.Description;
                ObjReturn.IsActive = response.Isactive;
                ObjReturn.CreatedBy = response.Createdby;
                ObjReturn.CreatedDate = response.Createddate;
                ObjReturn.UpdatedBy = response.Updatedby;
                ObjReturn.UpdatedDate = response.Updateddate;

            }

            return ObjReturn;
        }

        public async Task<int> Insert(UserRoleVM entity)
        {
            Userrole ObjUserRole = new Userrole();
            var response = await _context.Userroles.Where(x => x.Role.ToLower() == entity.Role.ToLower()).FirstOrDefaultAsync();
            if (response == null)
            {
                ObjUserRole.Role = entity.Role;
                ObjUserRole.Description = entity.Description;
                ObjUserRole.Isactive = entity.IsActive;
                ObjUserRole.Createdby =0;
                ObjUserRole.Createddate = DateTime.Now;
                _context.Add(ObjUserRole);
                await _context.SaveChangesAsync();
                return (int)ObjUserRole.Roleid;
            }
            else { return 0; }
        }
        
        public Task<int> InsertRange(IEnumerable<UserRoleVM> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UserRoleVM>> List()
        {
            List<UserRoleVM> lstUserRole = new List<UserRoleVM>();
            var response = await _context.Userroles.ToListAsync();
            if (response != null)
            {
                foreach (var item in response)
                {
                    UserRoleVM ObjRole = new UserRoleVM();
                    ObjRole.RoleId = item.Roleid;
                    ObjRole.Role = item.Role;
                    ObjRole.Description = item.Description;
                    ObjRole.IsActive = item.Isactive;
                    ObjRole.CreatedBy = item.Createdby;
                    ObjRole.CreatedDate = item.Createddate;
                    ObjRole.UpdatedBy = item.Updatedby;
                    ObjRole.UpdatedDate = item.Updateddate;
                    lstUserRole.Add(ObjRole);
                }
            }

            return lstUserRole;
        }

        public Task<List<UserRoleVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(UserRoleVM entity)
        {
            var ObjUserRole = await _context.Userroles.Where(x => x.Role == entity.Role).FirstOrDefaultAsync();

            if (ObjUserRole != null)
            {
                ObjUserRole.Role = entity.Role;
                ObjUserRole.Description = entity.Description;
                ObjUserRole.Isactive = entity.IsActive;
                ObjUserRole.Createdby = 0;
                ObjUserRole.Createddate = DateTime.Now;
                _context.Userroles.Update(ObjUserRole);
                return await _context.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        public Task<int> UpdateRange(IEnumerable<UserRoleVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
