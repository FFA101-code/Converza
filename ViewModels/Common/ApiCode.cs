using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public static class ApiCode
    {

        public static int Ok = 00;
        public static int NoData = 01;
        public static int Error = 02;
        public static int InvalidCredential = 03;
        public static int UnAuthorizeToken = 401;
        public static int UnAuthorizeIp = 04;
        public static int ValidationError = 05;
        public static int AlreadyVarified = 06;
        public static int AlreadySubmitted = 07;
        public static int APIIntegrationDisabled = 08;

    }
}
