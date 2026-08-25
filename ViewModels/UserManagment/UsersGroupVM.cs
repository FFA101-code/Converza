using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class UsersGroupVM
    {
        public List<Groups> groupsList { get; set; }
        public List<Users> usersList { get; set; }
    }
    public class Groups {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
    }
    public class Users
    {
        public long UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
