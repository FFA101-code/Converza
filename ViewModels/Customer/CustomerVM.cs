using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Customers
{
    public class CustomerVM
    {
        public long Id { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string ContactNo { get; set; }
        public string Cnic { get; set; }
        public string IpAddress { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Connectionid { get; set; }
        public string Mobiletoken { get; set; }

    }
}
