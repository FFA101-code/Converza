using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class WhatsappNumber
    {
        public int Id { get; set; }
        public string PhoneId { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        public bool? IsActive { get; set; }
        public int Organizationid { get; set; }
    }
}
