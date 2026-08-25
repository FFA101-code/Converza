using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Fcmconfigurationscount
    {
        public int Id { get; set; }
        public long Customerid { get; set; }
        public int NotificationsCount { get; set; }
    }
}
