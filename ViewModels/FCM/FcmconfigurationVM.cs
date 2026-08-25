using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.FCM
{
    public class FcmConfigurationVM
    {
        public int Id { get; set; }
        public string Senderid { get; set; }
        public string Serverkey { get; set; }
        public bool Iscustomer { get; set; }
        public string Apptype { get; set; }
        public int NotificationsCount { get; set; }
    }
}
