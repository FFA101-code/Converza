using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class IndicateTyping
    {
        public string conversationUId { get; set; }
        public string Name { get; set; }
        public long Id { get; set; }
        public bool IsFromWidget { get; set; }
        public int CallerAppType { get; set; } 
    }
}
