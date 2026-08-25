using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public class KnowledgeBaseCategory
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
