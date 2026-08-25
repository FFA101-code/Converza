using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Channel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int? Source { get; set; }
        public string ConfigId { get; set; }
        public int Organizationid { get; set; }
    }
}
