using DataAccessLayer.CommonFunctions;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ChatModule.Helpers
{
    public class ChatHubAccessTokenHelper
    {
        // Get chathub acess token against channel id
        public static async Task<string> GetChatHubAccessToken(string channelId)
        {
            string widgetToken = "";

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(CommonFunctions.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("Channelid", channelId.ToString()),

                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = CommonFunctions.Issuer,
                Audience = CommonFunctions.Issuer,
                Expires = DateTime.Now.AddHours(1), // Generating token on every message therefore expiry does not matter
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            widgetToken = tokenHandler.WriteToken(token);
            await Task.Yield();
            return widgetToken;
        }
    }
}

