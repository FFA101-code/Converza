using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Roleactionmapping
    {
        public long Actionid { get; set; }
        public long Roleid { get; set; }
        public int? Accesslevel { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updateby { get; set; }
        public DateTime? Updatedate { get; set; }

        public virtual Action Action { get; set; }
        public virtual Userrole Role { get; set; }
    }
}
