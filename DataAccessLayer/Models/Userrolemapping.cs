using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Userrolemapping
    {
        public long Userid { get; set; }
        public long Roleid { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updateby { get; set; }
        public DateTime? Updatedate { get; set; }

        public virtual Userrole Role { get; set; }
        public virtual Usermaster User { get; set; }
    }
}
