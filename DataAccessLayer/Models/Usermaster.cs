using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Usermaster
    {
        public Usermaster()
        {
            Usergroupmappings = new HashSet<Usergroupmapping>();
            Userrolemappings = new HashSet<Userrolemapping>();
        }

        public long Userid { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Contactno { get; set; }
        public string Contactemail { get; set; }
        public DateTime? Lastlogindate { get; set; }
        public bool? Userblocked { get; set; }
        public DateTime? Bolckeddate { get; set; }
        public bool? Isfirstlogin { get; set; }
        public DateTime? Passwordexpirydate { get; set; }
        public int? Loginattemptcount { get; set; }
        public bool Isactive { get; set; }
        public string Userphoto { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updatedby { get; set; }
        public DateTime? Updateddate { get; set; }
        public bool Issuperadmin { get; set; }
        public bool Ispasswordreset { get; set; }
        public string Userconnectionid { get; set; }
        public string DeviceToken { get; set; }
        public string Mobileuserconnectionid { get; set; }
        public int Organizationid { get; set; }

        public virtual ICollection<Usergroupmapping> Usergroupmappings { get; set; }
        public virtual ICollection<Userrolemapping> Userrolemappings { get; set; }
    }
}
