using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using DataAccessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.UserManagment;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class InvitationController : ControllerBase
    {
        private readonly IInvitationRepository _invitationRepository;
        private readonly IEmailService _emailService;
        private readonly converzaContext _context;
        private readonly IOptions<AppSettings> _appSettings;

        public InvitationController(
            IInvitationRepository invitationRepository,
            IEmailService emailService,
            converzaContext context,
            IOptions<AppSettings> appSettings)
        {
            _invitationRepository = invitationRepository;
            _emailService = emailService;
            _context = context;
            _appSettings = appSettings;
        }

        [Authorize]
        [HttpPost]
        public async Task<ApiResponse<InvitationVM>> Invite(InvitationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            // Check if email already registered
            var existingUser = await _context.Usermasters.IgnoreQueryFilters()
                .Where(x => x.Contactemail.ToLower() == model.Email.ToLower())
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = "This email is already registered." };
            }

            // Check if already invited (pending)
            var existingInvite = await _context.Invitations
                .Where(x => x.Email.ToLower() == model.Email.ToLower() && !x.IsAccepted && x.ExpiresOn > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (existingInvite != null)
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = "An active invitation already exists for this email." };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");
            long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");
            model.InvitedBy = userId;

            var result = await _invitationRepository.CreateInvitation(model);
            if (result <= 0)
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = ApiMessages.Failure };
            }

            // Send invitation email
            var org = await _context.Organizations.Where(x => x.Id == orgId).FirstOrDefaultAsync();
            var inviter = await _context.Usermasters.Where(x => x.Userid == userId).FirstOrDefaultAsync();
            string inviterName = inviter != null ? inviter.Firstname + " " + inviter.Lastname : "An admin";
            string orgName = org?.Name ?? "your organization";

            string emailBody = GetInvitationEmailBody(orgName, inviterName, model.Token, model.RoleName);
            await _emailService.SendEmailAsync(
                model.Email,
                $"You've been invited to join {orgName} on Converza",
                emailBody,
                orgId
            );

            // Update onboarding status
            var onboarding = await _context.OnboardingStatuses
                .Where(x => x.Organizationid == orgId).FirstOrDefaultAsync();
            if (onboarding != null && !onboarding.HasInvitedAgent)
            {
                onboarding.HasInvitedAgent = true;
                await _context.SaveChangesAsync();
            }

            return new ApiResponse<InvitationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = model };
        }

        [Authorize]
        [HttpGet]
        public async Task<ApiResponse<List<InvitationVM>>> GetPending()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<InvitationVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _invitationRepository.GetPendingInvitations();
            return new ApiResponse<List<InvitationVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
        }

        [Authorize]
        [HttpDelete]
        public async Task<ApiResponse<InvitationVM>> Revoke(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var result = await _invitationRepository.RevokeInvitation(id);
            return new ApiResponse<InvitationVM>()
            {
                IsSuccess = result > 0,
                Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure
            };
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ApiResponse<InvitationVM>> Validate(string token)
        {
            var invitation = await _invitationRepository.GetInvitationByToken(token);
            if (invitation == null)
            {
                return new ApiResponse<InvitationVM>() { IsSuccess = false, Message = "Invalid or expired invitation." };
            }

            return new ApiResponse<InvitationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = invitation };
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ApiResponse<LoggedUserVM>> Accept(AcceptInvitationVM model)
        {
            var response = new ApiResponse<LoggedUserVM>();

            try
            {
                // Get and validate invitation
                var invitation = await _context.Invitations.IgnoreQueryFilters()
                    .Where(x => x.Token == model.Token && !x.IsAccepted && x.ExpiresOn > DateTime.UtcNow)
                    .FirstOrDefaultAsync();

                if (invitation == null)
                {
                    response.Message = "Invalid or expired invitation.";
                    return response;
                }

                // Check email not already taken
                var existingUser = await _context.Usermasters.IgnoreQueryFilters()
                    .Where(x => x.Contactemail.ToLower() == invitation.Email.ToLower())
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    response.Message = "This email is already registered.";
                    return response;
                }

                int orgId = invitation.Organizationid;

                // Find appropriate role
                var role = await _context.Userroles.IgnoreQueryFilters()
                    .Where(x => x.Organizationid == orgId && x.Role == invitation.RoleName && x.Isactive == true)
                    .FirstOrDefaultAsync();

                // If no matching role found, create an Agent role
                if (role == null)
                {
                    role = new Userrole
                    {
                        Role = invitation.RoleName ?? "Agent",
                        Description = invitation.RoleName ?? "Agent",
                        Isactive = true,
                        Issuperadmin = false,
                        Organizationid = orgId,
                        Createddate = DateTime.Now
                    };
                    _context.Userroles.Add(role);
                    await _context.SaveChangesAsync();

                    // Create role-action mappings with restricted access
                    var allActions = await _context.Actions.ToListAsync();
                    foreach (var action in allActions)
                    {
                        _context.Roleactionmappings.Add(new Roleactionmapping
                        {
                            Roleid = role.Roleid,
                            Actionid = action.Actionid,
                            Accesslevel = 2, // RestrictedAccess
                            Createddate = DateTime.Now
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                // Create user
                var newUser = new Usermaster
                {
                    Firstname = model.FirstName,
                    Lastname = model.LastName,
                    Username = invitation.Email,
                    Password = DataAccessLayer.CommonFunctions.CommonFunctions.MD5Hash(model.Password),
                    Contactno = model.ContactNo ?? "",
                    Contactemail = invitation.Email,
                    Isactive = true,
                    Issuperadmin = false,
                    Ispasswordreset = false,
                    Organizationid = orgId,
                    Createddate = DateTime.Now,
                    Createdby = invitation.InvitedBy
                };

                _context.Usermasters.Add(newUser);
                await _context.SaveChangesAsync();

                // Create user-role mapping
                _context.Userrolemappings.Add(new Userrolemapping
                {
                    Userid = newUser.Userid,
                    Roleid = role.Roleid,
                    Createddate = DateTime.Now
                });
                await _context.SaveChangesAsync();

                // Create user-group mapping if group specified
                if (invitation.UserGroupId.HasValue && invitation.UserGroupId > 0)
                {
                    _context.Usergroupmappings.Add(new Usergroupmapping
                    {
                        Userid = newUser.Userid,
                        Usergroupid = invitation.UserGroupId.Value,
                        Createddate = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                }

                // Mark invitation as accepted
                invitation.IsAccepted = true;
                _context.Invitations.Update(invitation);
                await _context.SaveChangesAsync();

                // Generate JWT
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_appSettings.Value.Secret);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim("UserId", newUser.Userid.ToString()),
                        new Claim("Name", newUser.Firstname),
                        new Claim("Email", newUser.Contactemail),
                        new Claim("IsSuperAdmin", "False"),
                        new Claim("AccessLevel", "2"),
                        new Claim("OrganizationId", orgId.ToString()),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    }),
                    Issuer = _appSettings.Value.Issuer,
                    Audience = _appSettings.Value.Issuer,
                    Expires = DateTime.Now.AddHours(5),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                response.IsSuccess = true;
                response.Message = "Account created successfully.";
                response.Result = new LoggedUserVM
                {
                    UserId = newUser.Userid,
                    UserName = newUser.Username,
                    FullName = newUser.Firstname + " " + newUser.Lastname,
                    Email = newUser.Contactemail,
                    IsSuperAdmin = false,
                    OrganizationId = orgId,
                    Token = tokenHandler.WriteToken(token),
                    ValidTo = DateTime.Now.AddHours(5),
                    Message = "Invitation accepted."
                };
            }
            catch (Exception ex)
            {
                response.Message = "Failed to accept invitation: " + ex.Message;
            }

            return response;
        }

        private string GetInvitationEmailBody(string orgName, string inviterName, string token, string roleName)
        {
            return $@"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: #1976d2; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0;'>
        <h1 style='margin: 0;'>Converza</h1>
    </div>
    <div style='padding: 30px; border: 1px solid #e0e0e0; border-top: none; border-radius: 0 0 8px 8px;'>
        <h2>You've been invited!</h2>
        <p><strong>{inviterName}</strong> has invited you to join <strong>{orgName}</strong> on Converza as a <strong>{roleName}</strong>.</p>
        <p>Click the button below to create your account and get started:</p>
        <div style='text-align: center; margin: 30px 0;'>
            <a href='https://converza.io/accept-invitation?token={token}'
               style='background: #1976d2; color: white; padding: 14px 28px; text-decoration: none; border-radius: 6px; font-size: 16px;'>
                Accept Invitation
            </a>
        </div>
        <p style='color: #666; font-size: 13px;'>This invitation expires in 7 days. If you didn't expect this invitation, you can ignore this email.</p>
    </div>
</body>
</html>";
        }
    }
}
