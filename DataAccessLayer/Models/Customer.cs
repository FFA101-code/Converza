using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Customer
    {
        public long Id { get; set; }
        public string Fullname { get; set; }
        public string Emailaddress { get; set; }
        public string Contactno { get; set; }
        public string Cnic { get; set; }
        public string Ipaddress { get; set; }
        public DateTime? Createddate { get; set; }
        public string Connectionid { get; set; }
        public string Mobiletoken { get; set; }
        public string Mobileconnectionid { get; set; }
        public int Organizationid { get; set; }
    }
}
