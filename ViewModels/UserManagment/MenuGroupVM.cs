using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class MenuGroupVM
    {
        public List<Menu> Menu { get; set; }
    }

    public class Menu
    {
        public string Icon {  get; set; }
        public string Name { get; set; }
        public string URL { get; set; }
        public List<Menu> ChildMenu { get; set; }
        public bool IsGlobalAccess { get; set; }
        public bool IsGroupAccess { get; set; }
        public long ActionId { get; set; }

    }
}
