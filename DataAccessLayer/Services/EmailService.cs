using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace DataAccessLayer.Services
{
    public class EmailService : IEmailService
    {
        private readonly converzaContext _context;
        private readonly IConfiguration _configuration;

        public EmailService(converzaContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody, int organizationId)
        {
            try
            {
                // Try org-level SMTP config first
                var smtpConfig = await _context.SmtpConfigurations
                    .Where(x => x.Organizationid == organizationId && x.IsActive)
                    .FirstOrDefaultAsync();

                string host, username, password, fromEmail, fromName;
                int port;
                bool useSsl;

                if (smtpConfig != null)
                {
                    host = smtpConfig.SmtpHost;
                    port = smtpConfig.SmtpPort;
                    username = smtpConfig.SmtpUsername;
                    password = smtpConfig.SmtpPassword;
                    fromEmail = smtpConfig.FromEmail;
                    fromName = smtpConfig.FromName;
                    useSsl = smtpConfig.UseSsl;
                }
                else
                {
                    // Fallback to system-level config from appsettings.json
                    var smtpSection = _configuration.GetSection("SmtpSettings");
                    host = smtpSection["Host"];
                    port = int.Parse(smtpSection["Port"] ?? "587");
                    username = smtpSection["Username"];
                    password = smtpSection["Password"];
                    fromEmail = smtpSection["FromEmail"] ?? "noreply@converza.com";
                    fromName = smtpSection["FromName"] ?? "Converza";
                    useSsl = true;
                }

                if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(username))
                {
                    return false;
                }

                using (var client = new SmtpClient(host, port))
                {
                    client.Credentials = new NetworkCredential(username, password);
                    client.EnableSsl = useSsl;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail, fromName),
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    };
                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
