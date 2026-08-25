using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Action
    {
        public Action()
        {
            Roleactionmappings = new HashSet<Roleactionmapping>();
        }

        public long Actionid { get; set; }
        public string Actionname { get; set; }
        public string Description { get; set; }
        public int? Parentactionid { get; set; }
        public int? Actionorder { get; set; }
        public string Actionurl { get; set; }
        public string Applicationcode { get; set; }
        public string Iconstyle { get; set; }
        public bool? Isactive { get; set; }
        public long? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public long? Updateby { get; set; }
        public DateTime? Updatedate { get; set; }

        public virtual ICollection<Roleactionmapping> Roleactionmappings { get; set; }
    }
}
