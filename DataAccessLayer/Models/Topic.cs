using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Topic
    {
        public long TopicId { get; set; }
        public int Organizationid { get; set; }
        public long GroupId { get; set; }
        public long BotId { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
        public string ProfilePic { get; set; }
        public bool IsGroupAssigned { get; set; }
        public int TopicVisibility { get; set; }
        public string CustomText { get; set; }
        public bool IsTriggerBot { get; set; }
        public int BotSchedule { get; set; }
        public bool? IsActive { get; set; }
    }
}
