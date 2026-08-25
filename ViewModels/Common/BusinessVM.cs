using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class BusinessVM
    {
        public int BusinessId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string OfflineMessage { get; set; }
        public string OnlineMessage { get; set; }
       // public string channelid { get; set; }
        public bool is_active { get; set; }
        public List<BusinessDay> BusinessDays { get; set; }
    }
    public class BusinessDay
    {
        public int day_index { get; set; }
        public bool is_active { get; set; }
        public List<BusinessHour> BusinessHours { get; set; }
    }
    public class BusinessHour
    {
        public int? start_time { get; set; }
        public int? end_time { get; set; }
    }

    public class VaildBusinessHourVM
    {
        public string Message { get; set; } = "";
        public bool IsOnline { get; set; }
    }
}


