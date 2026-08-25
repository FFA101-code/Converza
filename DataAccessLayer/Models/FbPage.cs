using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class FbPage
    {
        public int Id { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string PageToken { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public bool? IsActive { get; set; }
        public string UserId { get; set; }
        public int Organizationid { get; set; }
    }
}
