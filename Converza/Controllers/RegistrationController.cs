using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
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
    public class RegistrationController : ControllerBase
    {
        private readonly converzaContext _context;
        private readonly IOptions<AppSettings> _appSettings;

        public RegistrationController(converzaContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ApiResponse<LoggedUserVM>> Register(RegisterOrganizationVM model)
        {
            var response = new ApiResponse<LoggedUserVM>();

            try
            {
                // Check if email already exists (globally unique)
                var existingUser = await _context.Usermasters.IgnoreQueryFilters()
                    .Where(x => x.Contactemail.ToLower() == model.AdminEmail.ToLower())
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    response.Message = "Email already registered.";
                    return response;
                }

                // 1. Create Organization
                var organization = new Organization
                {
                    Name = model.OrgName,
                    Displayname = model.OrgName,
                    Timezone = model.Timezone,
                    Email = model.AdminEmail,
                    Phone = model.Phone ?? ""
                };

                _context.Organizations.Add(organization);
                await _context.SaveChangesAsync();

                int orgId = organization.Id;

                // 2. Create default Admin role for this organization
                var adminRole = new Userrole
                {
                    Role = "Admin",
                    Description = "Organization Administrator",
                    Isactive = true,
                    Issuperadmin = true,
                    Organizationid = orgId,
                    Createddate = DateTime.Now
                };

                _context.Userroles.Add(adminRole);
                await _context.SaveChangesAsync();

                // 3. Create role-action mappings (copy all actions to the new role)
                var allActions = await _context.Actions.ToListAsync();
                foreach (var action in allActions)
                {
                    _context.Roleactionmappings.Add(new Roleactionmapping
                    {
                        Roleid = adminRole.Roleid,
                        Actionid = action.Actionid,
                        Accesslevel = 0, // GlobalAccess
                        Createddate = DateTime.Now
                    });
                }
                await _context.SaveChangesAsync();

                // 4. Create admin user
                var adminUser = new Usermaster
                {
                    Firstname = model.AdminFirstName,
                    Lastname = model.AdminLastName,
                    Username = model.AdminEmail,
                    Password = DataAccessLayer.CommonFunctions.CommonFunctions.MD5Hash(model.AdminPassword),
                    Contactno = model.Phone ?? "",
                    Contactemail = model.AdminEmail,
                    Isactive = true,
                    Issuperadmin = true,
                    Ispasswordreset = false,
                    Organizationid = orgId,
                    Createddate = DateTime.Now,
                    Createdby = 0
                };

                _context.Usermasters.Add(adminUser);
                await _context.SaveChangesAsync();

                // 5. Create user-role mapping
                _context.Userrolemappings.Add(new Userrolemapping
                {
                    Userid = adminUser.Userid,
                    Roleid = adminRole.Roleid,
                    Createddate = DateTime.Now
                });
                await _context.SaveChangesAsync();

                // 6. Create onboarding status
                _context.OnboardingStatuses.Add(new OnboardingStatus
                {
                    Organizationid = orgId,
                    CreatedOn = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();

                // 7. Generate JWT token with OrganizationId
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_appSettings.Value.Secret);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim("UserId", adminUser.Userid.ToString()),
                        new Claim("Name", adminUser.Firstname),
                        new Claim("Email", adminUser.Contactemail),
                        new Claim("IsSuperAdmin", "True"),
                        new Claim("AccessLevel", "0"),
                        new Claim("OrganizationId", orgId.ToString()),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    }),
                    Issuer = _appSettings.Value.Issuer,
                    Audience = _appSettings.Value.Issuer,
                    Expires = DateTime.Now.AddHours(5),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                var result = new LoggedUserVM
                {
                    UserId = adminUser.Userid,
                    UserName = adminUser.Username,
                    FullName = adminUser.Firstname + " " + adminUser.Lastname,
                    Email = adminUser.Contactemail,
                    IsSuperAdmin = true,
                    OrganizationId = orgId,
                    Token = tokenHandler.WriteToken(token),
                    ValidTo = DateTime.Now.AddHours(5),
                    Message = "Registration successful."
                };

                response.IsSuccess = true;
                response.Message = "Registration successful.";
                response.Result = result;
            }
            catch (Exception ex)
            {
                response.Message = "Registration failed: " + ex.Message;
            }

            return response;
        }
    }
}
