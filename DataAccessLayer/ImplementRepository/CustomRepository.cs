using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class CustomRepository : ICustomRepository
    {

        private converzaContext _context = null;
        private readonly IOptions<AppSettings> _appSettings;

        public CustomRepository(converzaContext _context, IOptions<AppSettings> appSettings)
        {
            this._context = _context;
            this._appSettings = appSettings;

        }

        public async Task<string> GetToken(string channelId)
        {
            string widgetToken = "";
            var channel = _context.Channels.Where(x => x.Id == channelId).FirstOrDefault();

            if (channel == null)
            {
                return  widgetToken="01";
            }
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Value.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("Channelid", channelId.ToString()),

                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = _appSettings.Value.Issuer,
                Audience = _appSettings.Value.Issuer,
                Expires = DateTime.Now.AddHours(5), //expiration of token
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            widgetToken = tokenHandler.WriteToken(token);
            await Task.Yield();
            return widgetToken;
        }
    }
}
