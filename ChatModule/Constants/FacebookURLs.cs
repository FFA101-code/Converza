using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class FacebookURLs
    {
        public static string GetClientInfo = @"https://graph.facebook.com/v{0}/{1}?fields=name&access_token={2}";
        public static string Authentication = @"https://graph.facebook.com/v{0}/{1}/accounts?access_token={2}";
        public static string LinkWithPage = @"https://graph.facebook.com/v{0}/{1}/subscribed_apps";
        public static string PostMessage = @"https://graph.facebook.com/v{0}/{1}/messages";

    }
}