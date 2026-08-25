using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Conversationdetail
    {
        public long Id { get; set; }
        public string Conversationid { get; set; }
        public long Fromuserid { get; set; }
        public long Touserid { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool? Isfromwidget { get; set; }
        public int Tiggerevent { get; set; }
        public long? Groupid { get; set; }
        public string Type { get; set; }
        public string Documentorignalname { get; set; }
        public string Documentname { get; set; }
        public string DocumentType { get; set; }
        public string Icon { get; set; }
        public string Timezone { get; set; }
        public bool? IsSeen { get; set; }
        public string Caption { get; set; }
        public string TempChatId { get; set; }
        public bool? Sendtocustomer { get; set; }
    }
}
