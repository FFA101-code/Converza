using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Text;
using ViewModels.Common;

namespace Converza.Common
{
    public static class TokenValidator
    {
        public static bool IsValidToken(HttpRequest Request)
        {
            if (JWTService.ValidateToken(Request.Headers[HeaderNames.Authorization].ToString().Replace("Bearer ", "")))
                return true;
            else
                return false;
        }
    }
}
