using System;
using System.Collections.Generic;
using System.Text;
using ViewModels.Common;

namespace ChatModule.Common.ChatHub_Helpers
{
    public class BulkSendPrivateMessageVM
    {
        public List<ConversationVM> conversationVMList { get; set; }
    }
}
