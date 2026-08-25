using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class UserGroupVM
    {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        
    }
}
