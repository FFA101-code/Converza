using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.ChatHubViewModels
{
    public class TopicsVM
    {
        public long TopicId { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public long BotId { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
        public bool IsGroupAssigned { get; set; }
        public int TopicVisibility { get; set; }
        public string CustomText { get; set; }
        public bool IsTriggerBot { get; set; }
        public int BotSchedule { get; set; }
        public bool? IsActive { get; set; }
        public int ErrorCode { get; set; }
    }

    public class TopicsDetailVM
    {
        public bool status { get; set; }
        public List<TopicList> TopicList { get; set; }
    }

    public class TopicList
    {
        public long TopicId { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public long BotId { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
        public bool IsGroupAssigned { get; set; }
        public int TopicVisibility { get; set; }
        public string CustomText { get; set; }
        public bool IsTriggerBot { get; set; }
        public int BotSchedule { get; set; }
        public bool? IsActive { get; set; }
        public int ErrorCode { get; set; }
    }
}
