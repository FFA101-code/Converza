using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
   public  class UserRoleMappingVM
    {
      
        public long RoleId { get; set; }
        public string RoleName { get; set; }
        public List<MappedUsers> ListmappedUsers { get; set; }
    }

    public class MappedUsers
    {

        public long UserId { get; set; }
        public string UserName { get; set; }

    }

}
