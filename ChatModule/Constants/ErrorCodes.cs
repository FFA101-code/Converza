using System;
using System.Collections.Generic;
using System.Text;

namespace ChatModule.Constants
{
    public static class ErrorCodes
    {
        public static string ErrorCode101 = "101";
        public static string ErrorCode101Desc = "CustomerId can not be null.";

        public static string ErrorCode102 = "102";
        public static string ErrorCode102Desc = "Customer does not exist.";

        public static string ErrorCode103 = "103";
        public static string ErrorCode103Desc = "Message can not be empty.";

        public static string ErrorCode104 = "104";
        public static string ErrorCode104Desc = "Message temp chat id already processed.";

        public static string ErrorCode105 = "105";
        public static string ErrorCode105Desc = "Message temp chat id can not be null.";

    }
}
