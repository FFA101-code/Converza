using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Converza.Fb_Chat_Models
{
    #region RESEIVE MESSAGE FROM WEBHOOK MODELS
    public class Message
    {
        public string mid { get; set; }
        public string text { get; set; }
    }

    public class Recipient
    {
        public string id { get; set; }
    }

    public class Root
    {
        public string field { get; set; }
        public Value value { get; set; }
    }

    public class Sender
    {
        public string id { get; set; }
    }

    public class Value
    {
        public Sender sender { get; set; }
        public Recipient recipient { get; set; }
        public string timestamp { get; set; }
        public Message message { get; set; }
    }
    #endregion

    #region LINK PAGES TO FACEBOOK APP MODELS
    public class Data
    {
        public string access_token { get; set; }
        public string category { get; set; }
        public string name { get; set; }
        public string id { get; set; }

    }


    public class RootObject
    {
        public List<Data> data { get; set; }
    }
    #endregion
}
