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
    public class UserWiseGroupRepository : IGenericRepository<UsersGroupVM>
    {
        private converzaContext _context = null;
        public UserWiseGroupRepository(converzaContext _context)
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

        public async Task<UsersGroupVM> FirstWithFilter(object Id)
        {
            UsersGroupVM ObjReturn = new UsersGroupVM();
          
            var groupsList=await _context.Usergroupmappings.Where(x => x.Userid == (long)Id).ToListAsync();
           
            if (groupsList.Count > 0)
            {
                ObjReturn.groupsList = new List<Groups>();
                ObjReturn.usersList = new List<Users>();
                foreach (var item in groupsList)
                {
                 var listData= await  _context.Usergroupmappings.Where(x => x.Usergroupid == item.Usergroupid).ToListAsync();

                    ObjReturn.groupsList.Add(new Groups
                    {
                        GroupId = item.Usergroupid,
                        GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.Usergroupid).Select(x => x.Groupname).FirstOrDefault()
                    }) ;
                    foreach (var item1 in listData)
                    {
                        ObjReturn.usersList.Add(new Users
                        {
                            UserId = item.Userid,
                            FirstName = _context.Usermasters.Where(x => x.Userid == item1.Userid).Select(x => x.Firstname).FirstOrDefault(),
                            LastName = _context.Usermasters.Where(x => x.Userid == item1.Userid).Select(x => x.Lastname).FirstOrDefault(),
                        });
                    }
                }
            }

            return ObjReturn;

        }

        public Task<int> Insert(UsersGroupVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> InsertRange(IEnumerable<UsersGroupVM> entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<UsersGroupVM>> List()
        {
            throw new NotImplementedException();
        }

        public Task<List<UsersGroupVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> Update(UsersGroupVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateRange(IEnumerable<UsersGroupVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
