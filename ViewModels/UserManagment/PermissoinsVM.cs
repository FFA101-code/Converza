using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class PermissoinsVM
    {
        public long RoleId { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public List<Permissoins> ListPermissoins { get; set; }
    }
    public class ChildActions
    {
        public long ParentId { get; set; }
        public long ActionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int AccesslevelCode { get; set; }

    }
    public class Permissoins
    {
       
        public long ActionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int AccesslevelCode { get; set; }
        public List<ChildActions> childActions { get; set; }

    }


}
