using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class ConversationTagMapping
    {
        public long Id { get; set; }
        public long ConversationId { get; set; }
        public long TagId { get; set; }
        public long AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
    }
}
