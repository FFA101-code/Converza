using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class ConversationTransfer
    {
        public long Id { get; set; }
        public long ConversationId { get; set; }
        public long FromAgentId { get; set; }
        public long ToAgentId { get; set; }
        public long? ToGroupId { get; set; }
        public string Note { get; set; }
        public DateTime TransferredOn { get; set; }
    }
}
