using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class ConversationsCountVM
    {
        public int NewCount { get; set; }
        public int AssignedCount { get; set; }
        public int ResolvedCount { get; set; }
        public int AllAssignedCount { get; set; }
    }
}
