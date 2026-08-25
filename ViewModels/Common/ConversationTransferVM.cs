using System;

namespace ViewModels.Common
{
    public class ConversationTransferVM
    {
        public long ConversationId { get; set; }
        public long ToAgentId { get; set; }
        public long? ToGroupId { get; set; }
        public string Note { get; set; }
    }

    public class TransferHistoryVM
    {
        public long Id { get; set; }
        public long ConversationId { get; set; }
        public string FromAgentName { get; set; }
        public string ToAgentName { get; set; }
        public string ToGroupName { get; set; }
        public string Note { get; set; }
        public DateTime TransferredOn { get; set; }
    }
}
