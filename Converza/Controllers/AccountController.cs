using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.UserManagment;
using Converza.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [AllowAnonymous]
    public class AccountController : ControllerBase
    {
        
        private readonly IUserMasterRepository _userMasterRepository;
        public AccountController(IUserMasterRepository _userMasterRepository)
        {
            this._userMasterRepository = _userMasterRepository;
        }

        [HttpPost]
        public async Task<ApiResponse<LoggedUserVM>> Login(LoginVM login)
        {
            var data = await _userMasterRepository.UserLogin(login);

            return new ApiResponse<LoggedUserVM>() { IsSuccess = data.MenuAccess != null ? true : false, Message = data.MenuAccess != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpPost]
        public async Task<ApiResponse<string>> Logout(LogoutVM logout)
        {
            var data = await _userMasterRepository.UserLogout(logout);
            return new ApiResponse<string>() { IsSuccess =  true, Message = ApiMessages.Success, Result = "" };
        }

    }
}
