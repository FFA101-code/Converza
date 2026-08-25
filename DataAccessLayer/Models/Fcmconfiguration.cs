using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Fcmconfiguration
    {
        public int Id { get; set; }
        public string Senderid { get; set; }
        public string Serverkey { get; set; }
        public bool Iscustomer { get; set; }
        public string Apptype { get; set; }
        public int Organizationid { get; set; }
    }
}
