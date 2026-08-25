using ChatModule.Services;
using ChatModule.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;
using Converza.Fb_Chat_Models;
using Converza.Services;
using ViewModels.ChatHubViewModels;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class WhatsAppController : Controller 
    {
        private readonly IWhatsAppService _whatsAppService;
        public WhatsAppController(IWhatsAppService whatsAppService)
        {
            _whatsAppService = whatsAppService;
        }     

        [AllowAnonymous]
        [HttpGet]
        public string WhatsAppWebhook(
          [FromQuery(Name = "hub.mode")] string mode,
          [FromQuery(Name = "hub.challenge")] string challenge,
          [FromQuery(Name = "hub.verify_token")] string verify_token)
        {
            try
            {
                if (verify_token.Equals("abc321"))
                {
                    return challenge;
                }

            }
            catch (Exception ex)
            {
                return "";
            }
            return "";
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> WhatsAppWebhook([FromBody] dynamic requestBody)
        {
            WriteRequestLog("WhatsApp Webhook Request", requestBody.ToString());

            var myJsonResponse = requestBody.ToString().Replace("ValueKind = Object : ", "").Trim();
            if (myJsonResponse != null)
            {
                var tasks = new[]
                {
                    await Task.Run(() =>   _whatsAppService.ReceiveMessageFromWhatsApp(myJsonResponse))
                };

                return Ok();

            }
            else
            {
                return NotFound();
            }
        }

    }
}
