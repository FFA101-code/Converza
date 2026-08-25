using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Userrole
    {
        public Userrole()
        {
            Roleactionmappings = new HashSet<Roleactionmapping>();
            Userrolemappings = new HashSet<Userrolemapping>();
        }

        public long Roleid { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public bool Isactive { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updatedby { get; set; }
        public DateTime? Updateddate { get; set; }
        public bool Issuperadmin { get; set; }
        public int Organizationid { get; set; }

        public virtual ICollection<Roleactionmapping> Roleactionmappings { get; set; }
        public virtual ICollection<Userrolemapping> Userrolemappings { get; set; }
    }
}
