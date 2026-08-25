using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.UserManagment;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace DataAccessLayer.ImplementRepository
{
    public class UserMasterRepository : IUserMasterRepository
    {
        private converzaContext _context = null;
        private readonly IOptions<AppSettings> _appSettings;

        public UserMasterRepository(converzaContext _context, IOptions<AppSettings> appSettings)
        {
            this._context = _context;
            this._appSettings = appSettings;
        }

        public async Task<int> Delete(long Id)
        {
            var existing = _context.Usermasters.Find(Id);
            _context.Usermasters.Remove(existing);    
            return await _context.SaveChangesAsync();
        }

        public async Task<UserMasterVM> GetById(long UserId)
        {
            UserMasterVM ObjReturn = new UserMasterVM();
            var respone =  _context.Usermasters.Where(x => x.Userid == UserId).FirstOrDefault();
            if (respone != null)
            {
                ObjReturn.UserId = respone.Userid;
                ObjReturn.FirstName = respone.Firstname;
                ObjReturn.LastName = respone.Lastname;
                ObjReturn.UserName = respone.Username;
                ObjReturn.ContactNo = respone.Contactno;
                ObjReturn.ContactEmail = respone.Contactemail;
                ObjReturn.LastLoginDate = respone.Lastlogindate;
                ObjReturn.UserBlocked = respone.Userblocked;
                ObjReturn.BolckedDate = respone.Bolckeddate;
                ObjReturn.IsFirstLogin = respone.Isfirstlogin;
                ObjReturn.PasswordExpiryDate = respone.Passwordexpirydate;
                ObjReturn.LoginAttemptCount = respone.Loginattemptcount;
                ObjReturn.IsActive = respone.Isactive;
                ObjReturn.UserPhoto = respone.Userphoto;
                ObjReturn.CreatedBy = respone.Createdby;
                ObjReturn.CreatedDate = respone.Createddate;
                ObjReturn.UpdatedBy = respone.Updatedby;
                ObjReturn.UpdatedDate = respone.Updateddate;
                ObjReturn.IsSuperAdmin = respone.Issuperadmin;
                ObjReturn.IsPasswordReset = respone.Ispasswordreset;
            }

            return ObjReturn;
        }

        public async Task<int> Insert(UserMasterVM entity)
        {
            Usermaster _UserMaster = new Usermaster();
            _UserMaster.Firstname = entity.FirstName;
            _UserMaster.Lastname = entity.LastName;
            _UserMaster.Username = entity.UserName;
            _UserMaster.Password = CommonFunctions.CommonFunctions.MD5Hash(entity.Password);
            _UserMaster.Contactno = entity.ContactNo;
            _UserMaster.Contactemail = entity.ContactEmail;
            _UserMaster.Lastlogindate = entity.LastLoginDate;
            _UserMaster.Userblocked = entity.UserBlocked;
            _UserMaster.Bolckeddate = entity.BolckedDate;
            _UserMaster.Isfirstlogin = entity.IsFirstLogin;
            _UserMaster.Passwordexpirydate = entity.PasswordExpiryDate;
            _UserMaster.Loginattemptcount = entity.LoginAttemptCount;
            _UserMaster.Isactive = entity.IsActive;
            _UserMaster.Userphoto = entity.UserPhoto;
            _UserMaster.Createdby = 0;
            _UserMaster.Createddate = DateTime.Now;
            _UserMaster.Issuperadmin = entity.IsSuperAdmin;
            _UserMaster.Ispasswordreset = entity.IsPasswordReset;
             _context.Usermasters.Add(_UserMaster);
            await _context.SaveChangesAsync();

            return (int)_UserMaster.Userid;
        }

        public async Task<List<UserMasterVM>> List()
        {
            List<UserMasterVM> lstReturn = new List<UserMasterVM>();
            var response = _context.Usermasters.ToList();
            foreach (var item in response)
            {
                UserMasterVM objuserMaster = new UserMasterVM();
                objuserMaster.UserId = item.Userid;
                objuserMaster.FirstName = item.Firstname;
                objuserMaster.LastName = item.Lastname;
                objuserMaster.UserName = item.Username;
                //objuserMaster.Password = item.Password;
                objuserMaster.ContactNo = item.Contactno;
                objuserMaster.ContactEmail = item.Contactemail;
                objuserMaster.LastLoginDate = item.Lastlogindate;
                objuserMaster.UserBlocked = item.Userblocked;
                objuserMaster.BolckedDate = item.Bolckeddate;
                objuserMaster.IsFirstLogin = item.Isfirstlogin;
                objuserMaster.PasswordExpiryDate = item.Passwordexpirydate;
                objuserMaster.LoginAttemptCount = item.Loginattemptcount;
                objuserMaster.IsActive = item.Isactive;
                objuserMaster.UserPhoto = item.Userphoto;
                objuserMaster.CreatedBy = item.Createdby;
                objuserMaster.CreatedDate = item.Createddate;
                objuserMaster.UpdatedBy = item.Updatedby;
                objuserMaster.UpdatedDate = item.Updateddate;
                objuserMaster.IsSuperAdmin = item.Issuperadmin;
                objuserMaster.IsPasswordReset = item.Ispasswordreset;
                lstReturn.Add(objuserMaster);
            }
            return lstReturn;
        }

        public async Task<int> Update(UserMasterVM entity)
        {
            var response =  _context.Usermasters.Where(x => x.Userid == entity.UserId).FirstOrDefault();
            if (response != null)
            {
                response.Userid = entity.UserId;
                response.Firstname = entity.FirstName;
                response.Lastname = entity.LastName;
                response.Username = entity.UserName;
                //response.Password = entity.Password;
                response.Contactno = entity.ContactNo;
                response.Contactemail = entity.ContactEmail;
                response.Lastlogindate = entity.LastLoginDate;
                //response.UserBlocked = entity.UserBlocked;
                //response.BolckedDate = entity.BolckedDate;
                response.Isfirstlogin = entity.IsFirstLogin;
                response.Passwordexpirydate = entity.PasswordExpiryDate;
                response.Loginattemptcount = entity.LoginAttemptCount;
                response.Isactive = entity.IsActive;
                response.Userphoto = entity.UserPhoto;
                response.Createdby = entity.CreatedBy;
                response.Createddate = entity.CreatedDate;
                //response.Updatedby = CommonFunctions.currentUser;
                response.Updateddate = DateTime.Now;
                response.Issuperadmin = entity.IsSuperAdmin;

                _context.Usermasters.UpdateRange(response);
                return await _context.SaveChangesAsync();

            }
            else
            {
                return 0;
            }
        }

        public async Task<LoggedUserVM> UserLogin(LoginVM model)
        { 
            LoggedUserVM ObjReturn = new LoggedUserVM();

            var savedPassword = CommonFunctions.CommonFunctions.MD5Hash(model.Password);
            var result = _context.Usermasters.Where(x => x.Contactemail.ToLower() == model.Email.ToLower()).FirstOrDefault();
            if (result == null)
            {
                ObjReturn.Message = "UserNotFound";
                return ObjReturn;
            }
            else if (result.Userblocked == true)
            {
                ObjReturn.Message = "User Blocked";
                return ObjReturn;
            }
            else if (!result.Isactive)
            {
                ObjReturn.Message = "User Inactive";
                return ObjReturn;
            }
            else if (result.Password == savedPassword)
            {
                string deviceToken = string.Empty;
                if (!string.IsNullOrEmpty(model.DeviceToken))
                {
                    deviceToken = result.DeviceToken == model.DeviceToken ? result.DeviceToken : model.DeviceToken;
                }
                else 
                {
                    deviceToken = result.DeviceToken;
                }

                ObjReturn.IsPasswordReset = result.Ispasswordreset;
                ObjReturn.IsSuperAdmin = result.Issuperadmin;
                ObjReturn.FullName = result.Firstname + " " + result.Lastname;
                ObjReturn.ProfileImageUrl = result.Userphoto;
                ObjReturn.Email = result.Contactemail;
                ObjReturn.UserId = result.Userid;
                ObjReturn.UserName = result.Username;
                ObjReturn.IsFirstTimeLogin = result.Isfirstlogin.GetValueOrDefault();
                ObjReturn.PasswordExpiryDate = result.Passwordexpirydate.GetValueOrDefault();
                ObjReturn.OrganizationId = result.Organizationid;
                // Generating Token
                var generateToke = await GetToken(result);
                ObjReturn.Token = generateToke.Token;
                ObjReturn.ValidTo = generateToke.ValidTo;
                result.Lastlogindate = DateTime.Now;
                result.Loginattemptcount = 0;
                result.DeviceToken = deviceToken;
                //result.Islogin = true;
                _context.Usermasters.Update(result);
                await _context.SaveChangesAsync();

                ObjReturn.MenuAccess = await FillMenu(result);
                //ObjReturn.AgentRolePermissions = generateToke.AgentRolePermissions;

            }
            else
            {
                ObjReturn.Message = "InvalidPassword";
                result.Loginattemptcount = result.Loginattemptcount.GetValueOrDefault() + 1;

                if (result.Loginattemptcount.GetValueOrDefault() >= 3)
                {
                    result.Userblocked = true;
                    result.Bolckeddate = DateTime.Now;
                }

                _context.Usermasters.Update(result);
                await _context.SaveChangesAsync();

                return ObjReturn;
            }


            return ObjReturn;
        }

        public async Task<bool> UserLogout(LogoutVM model)
        {
            var user = _context.Usermasters.Where(x => x.Userid == model.UserId).FirstOrDefault();
            
            if (user != null)
            {
                if (model.CallerAppType == (int)CallerAppType.AdminPortal)
                    user.Userconnectionid = "";
                else if (model.CallerAppType == (int)CallerAppType.AndroidAdmin || model.CallerAppType == (int)CallerAppType.IOSAdmin)
                    user.Mobileuserconnectionid = "";

                _context.Usermasters.Update(user);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task<List<MenuGroupVM>> FillMenu(Usermaster model)
        {
            List<MenuGroupVM> list = new List<MenuGroupVM>();

            var res = await GetMenu(x => x.Userid == model.Userid);
            var MenuGroupVM = res.Role.Roleactionmappings.Where(x => x.Action.Actionurl == null || x.Action.Actionurl == "" || x.Action.Parentactionid == null).OrderBy(x => x.Action.Actionorder).ToList();

            foreach (var item in MenuGroupVM)
            {
                MenuGroupVM obj = new MenuGroupVM();
                obj.Menu = new List<Menu>();
                obj.Menu.Add(new Menu
                {
                    Name = item.Action.Actionname,
                    Icon = item.Action.Iconstyle
                });
                obj.Menu[obj.Menu.Count - 1].ChildMenu = new List<Menu>();
                var submenu = res.Role.Roleactionmappings.Where(x => x.Action.Parentactionid == item.Action.Actionid).OrderBy(x => x.Action.Actionorder).ToList();
                foreach (var subitem in submenu)
                {
                    obj.Menu[obj.Menu.Count - 1].ChildMenu.Add(new Menu
                    {
                        ActionId = item.Action.Actionid,
                        Icon = subitem.Action.Iconstyle,
                        Name = subitem.Action.Actionname,
                        URL = subitem.Action.Actionurl
                    });
                }

                list.Add(obj);
            }

            return list;
        }

        private async Task<LoggedUserVM> GetToken(Usermaster user)
        {
            LoggedUserVM authUser = new LoggedUserVM();
            var res = await GetMenu(x => x.Userid == user.Userid);

            var userGroups = (from groupmapping in _context.Usergroupmappings
                              join Usergroup in _context.Usergroups on groupmapping.Usergroupid equals Usergroup.Usergroupid
                              where groupmapping.Userid == user.Userid
                              select new { Usergroup.Groupname}).ToList();



            //Start-Mapped Role Actions By User
            if (res == null)
            {
                return authUser;
            }         
            
            var action = res.Role.Roleactionmappings.ToList();
            if (action.Count > 0)
            {
                foreach (var item in action)
                {
                    AgentWiseRoleActionPermissonsVM Obj = new AgentWiseRoleActionPermissonsVM();
                    Obj.RoleId = item.Roleid;
                    Obj.RoleName = item.Role.Role;
                    Obj.ListPermissions = new List<Permissions>();
                    foreach (var items in item.Role.Roleactionmappings)
                    {
                        Obj.ListPermissions.Add(new Permissions
                        {
                            AccessLevelCode = items.Accesslevel,
                            AccessLevel = items.Accesslevel == 0 ? "GlobalAccess" : items.Accesslevel == 1 ? "GroupAccess" : "RestrictedAccess",
                            ActionId = items.Actionid
                        });

                    }
                    authUser.AgentRolePermissions = Obj;
                }
            }

            //End

            int? AccesslevelCode = res.Role.Roleactionmappings.Where(x => x.Accesslevel == 0).Select(c => c.Accesslevel).FirstOrDefault();
            //authentication successful so generate jwt token
          
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Value.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("UserId", user.Userid.ToString()),
                    new Claim("Name", user.Firstname.ToString()),
                    new Claim("Email", user.Contactemail),
                    new Claim("IsSuperAdmin", res.Role.Issuperadmin.ToString()),
                    new Claim("AccessLevel",AccesslevelCode.ToString()),
                    new Claim("Permissions",JsonConvert.SerializeObject(authUser.AgentRolePermissions)),
                    new Claim("Groups",JsonConvert.SerializeObject(userGroups)),
                    new Claim("OrganizationId", user.Organizationid.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = _appSettings.Value.Issuer,
                Audience = _appSettings.Value.Issuer,
                Expires = DateTime.Now.AddHours(5), //expiration of token
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            authUser.Token = tokenHandler.WriteToken(token);
            authUser.ValidTo = DateTime.Now.AddHours(5);
            authUser.Message = "Login successfully.";
            authUser.UserName = user.Username;
            authUser.UserId = user.Userid;
            await Task.Yield();
            return authUser;
        }

        private async Task<Userrolemapping> GetMenu(Expression<Func<Userrolemapping, bool>> predicates)
        {
            return await _context.Userrolemappings.Where(predicates).AsNoTracking().Include(x => x.Role).ThenInclude(x => x.Roleactionmappings).ThenInclude(x => x.Action).FirstOrDefaultAsync();
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        //Change Password
        public async Task<bool> ChangePassword(ChangePasswordVM model)
        {
           

            var result = _context.Usermasters.Where(x => x.Userid==model.UserId&& x.Isactive).FirstOrDefault();
            if (result == null)
            {
                return false;
            }
          
            else if (CommonFunctions.CommonFunctions.MD5Hash(model.NewPassword) == CommonFunctions.CommonFunctions.MD5Hash(model.ConfirmNewPassword))
            {
                result.Password = CommonFunctions.CommonFunctions.MD5Hash(model.NewPassword);
                _context.Usermasters.Update(result);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }

        }

    }

}
