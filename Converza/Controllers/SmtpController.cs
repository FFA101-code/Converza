using DataAccessLayer.Models;
using DataAccessLayer.Services;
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
    [Authorize]
    public class SmtpController : ControllerBase
    {
        private readonly converzaContext _context;
        private readonly IEmailService _emailService;

        public SmtpController(converzaContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<ApiResponse<SmtpConfigurationVM>> GetConfig()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<SmtpConfigurationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            var config = await _context.SmtpConfigurations
                .Where(x => x.Organizationid == orgId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                return new ApiResponse<SmtpConfigurationVM>() { IsSuccess = true, Message = ApiMessages.NoDataFound };
            }

            var result = new SmtpConfigurationVM
            {
                Id = config.Id,
                SmtpHost = config.SmtpHost,
                SmtpPort = config.SmtpPort,
                SmtpUsername = config.SmtpUsername,
                FromEmail = config.FromEmail,
                FromName = config.FromName,
                UseSsl = config.UseSsl,
                IsActive = config.IsActive
            };

            return new ApiResponse<SmtpConfigurationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = result };
        }

        [HttpPost]
        public async Task<ApiResponse<SmtpConfigurationVM>> SaveConfig(SmtpConfigurationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<SmtpConfigurationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            var existing = await _context.SmtpConfigurations
                .Where(x => x.Organizationid == orgId)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                existing.SmtpHost = model.SmtpHost;
                existing.SmtpPort = model.SmtpPort;
                existing.SmtpUsername = model.SmtpUsername;
                if (!string.IsNullOrEmpty(model.SmtpPassword))
                    existing.SmtpPassword = model.SmtpPassword;
                existing.FromEmail = model.FromEmail;
                existing.FromName = model.FromName;
                existing.UseSsl = model.UseSsl;
                existing.IsActive = model.IsActive;
                _context.SmtpConfigurations.Update(existing);
            }
            else
            {
                var config = new SmtpConfiguration
                {
                    Organizationid = orgId,
                    SmtpHost = model.SmtpHost,
                    SmtpPort = model.SmtpPort,
                    SmtpUsername = model.SmtpUsername,
                    SmtpPassword = model.SmtpPassword,
                    FromEmail = model.FromEmail,
                    FromName = model.FromName,
                    UseSsl = model.UseSsl,
                    IsActive = model.IsActive
                };
                _context.SmtpConfigurations.Add(config);
            }

            await _context.SaveChangesAsync();
            return new ApiResponse<SmtpConfigurationVM>() { IsSuccess = true, Message = ApiMessages.Success };
        }

        [HttpPost]
        public async Task<ApiResponse<string>> TestConfig(SmtpTestVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            bool sent = await _emailService.SendEmailAsync(
                model.TestEmail,
                "Converza SMTP Test",
                "<h2>SMTP Configuration Test</h2><p>If you're reading this, your SMTP configuration is working correctly!</p>",
                orgId
            );

            return new ApiResponse<string>()
            {
                IsSuccess = sent,
                Message = sent ? "Test email sent successfully." : "Failed to send test email. Check your SMTP configuration."
            };
        }
    }
}
