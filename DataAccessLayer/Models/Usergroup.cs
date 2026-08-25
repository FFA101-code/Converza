using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Usergroup
    {
        public Usergroup()
        {
            Usergroupmappings = new HashSet<Usergroupmapping>();
        }

        public long Usergroupid { get; set; }
        public string Groupname { get; set; }
        public string Description { get; set; }
        public bool? Isactive { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updateby { get; set; }
        public DateTime? Updatedate { get; set; }
        public int Organizationid { get; set; }
        public bool AutoAssignEnabled { get; set; }

        public virtual ICollection<Usergroupmapping> Usergroupmappings { get; set; }
    }
}
