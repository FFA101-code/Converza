using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Business
    {
        public Business()
        {
            Businessdays = new HashSet<Businessday>();
        }

        public int BusinessId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string OfflineMessage { get; set; }
        public int Organizationid { get; set; }
        public bool IsActive { get; set; }
        public string OnlineMessage { get; set; }

        public virtual ICollection<Businessday> Businessdays { get; set; }
    }
}
