using ChatModule.Helpers;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Converza.Common;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class WidgetController : ControllerBase
    {
        private readonly converzaContext _context;
        private readonly WidgetAuth _widgetAuth;

        public WidgetController(converzaContext context, WidgetAuth widgetAuth)
        {
            _context = context;
            _widgetAuth = widgetAuth;
        }

        [Authorize]
        [HttpGet]
        public async Task<ApiResponse<WidgetEmbedCodeVM>> GetEmbedCode(string channelId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<WidgetEmbedCodeVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var channel = await _context.Channels.Where(x => x.Id == channelId).FirstOrDefaultAsync();
            if (channel == null)
            {
                return new ApiResponse<WidgetEmbedCodeVM>() { IsSuccess = false, Message = "Channel not found" };
            }

            var org = await _context.Organizations.Where(x => x.Id == channel.Organizationid).FirstOrDefaultAsync();
            if (org == null)
            {
                return new ApiResponse<WidgetEmbedCodeVM>() { IsSuccess = false, Message = "Organization not found" };
            }

            var token = _widgetAuth.GetToken(channelId);

            var embedCode = $@"<!-- Converza Widget -->
<script>
  window.ConverzaConfig = {{
    channelId: '{channelId}',
    token: '{token}',
    color: '{org.WidgetColor ?? org.Orgcolor ?? "#1976d2"}',
    position: '{org.WidgetPosition ?? "bottom-right"}',
    welcomeMessage: '{EscapeJs(org.WidgetWelcomeMessage ?? "Hi! How can we help you?")}',
    buttonText: '{EscapeJs(org.WidgetButtonText ?? "Chat with us")}',
    displayName: '{EscapeJs(org.Displayname ?? org.Name)}',
    logo: '{org.Logo ?? ""}',
    showAgentPhoto: {org.WidgetShowAgentPhoto.ToString().ToLower()}
  }};
</script>
<script src=""https://widget.converza.io/widget.js"" async></script>
<!-- End Converza Widget -->";

            var result = new WidgetEmbedCodeVM
            {
                EmbedCode = embedCode,
                ChannelId = channelId,
                Token = token
            };

            return new ApiResponse<WidgetEmbedCodeVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = result };
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetConfig(string channelId)
        {
            var channel = await _context.Channels.IgnoreQueryFilters()
                .Where(x => x.Id == channelId).FirstOrDefaultAsync();

            if (channel == null)
            {
                return NotFound(new { message = "Channel not found" });
            }

            var org = await _context.Organizations
                .Where(x => x.Id == channel.Organizationid).FirstOrDefaultAsync();

            if (org == null)
            {
                return NotFound(new { message = "Organization not found" });
            }

            return Ok(new
            {
                color = org.WidgetColor ?? org.Orgcolor ?? "#1976d2",
                position = org.WidgetPosition ?? "bottom-right",
                welcomeMessage = org.WidgetWelcomeMessage ?? "Hi! How can we help you?",
                buttonText = org.WidgetButtonText ?? "Chat with us",
                displayName = org.Displayname ?? org.Name,
                logo = org.Logo ?? "",
                showAgentPhoto = org.WidgetShowAgentPhoto
            });
        }

        private static string EscapeJs(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "");
        }
    }
}
