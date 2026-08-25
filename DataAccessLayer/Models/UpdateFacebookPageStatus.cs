using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Models
{
    public partial class  UpdateFacebookPageStatus
    {
        public int  id { get; set; }
        public bool? in_active { get; set; }
    }
}