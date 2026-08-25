using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.ChatHubViewModels
{
    public class FacebookWebhookVM
    {
        public IList<Entry> entry { get; set; }
    }

    public class Entry
    {
        public string id { get; set; }
        public long time { get; set; }
        public IList<Messaging> messaging { get; set; }
        public IList<HopContext> hop_context { get; set; }
    }

    public class Messaging
    {
        public Sender sender { get; set; }
        public Recipient recipient { get; set; }
        public long timestamp { get; set; }
        public Message message { get; set; }
    }

    public class Sender
    {
        public string id { get; set; }
    }

    public class Recipient
    {
        public string id { get; set; }
    }

    public class Message
    {
        public string mid { get; set; }
        public string text { get; set; }
        public IList<Attachment> attachments { get; set; }
    }

    public class Attachment
    {
        public string type { get; set; }
        public Payload payload { get; set; }
    }

    public class Payload
    {
        public string url { get; set; }
    }

    public class HopContext
    {
        public long app_id { get; set; }
        public string metadata { get; set; }
    }

}

