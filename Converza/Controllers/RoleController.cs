using DataAccessLayer.CommonRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.UserManagment;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IGenericRepository<UserRoleVM> genericRepository;
        public RoleController(IGenericRepository<UserRoleVM> genericRepository)
        {
            this.genericRepository = genericRepository;
        }

        [HttpPost]
        public async Task<ApiResponse<List<UserRoleVM>>> SaveUserRole(UserRoleVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserRoleVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.Insert(model);
            return new ApiResponse<List<UserRoleVM>>() { IsSuccess = true, Message = data > 0 ? ApiMessages.Success :ApiMessages.RoleAlreadyExists, Result = null, Id = data };
        }

        [HttpGet]
        public async Task<ApiResponse<UserRoleVM>> GetRoleById(long RoleId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserRoleVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.FirstWithFilter(RoleId);
            return new ApiResponse<UserRoleVM>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<UserRoleVM>>> GetAllRole(bool isActive)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserRoleVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.List();

            if (isActive)
                data = data.Where(x => x.IsActive == true);

            return new ApiResponse<List<UserRoleVM>>() { IsSuccess = data.Count() > 0 ? true : false, Message = data.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpDelete]
        public async Task<ApiResponse<UserRoleVM>> DeleteRoleById(long OrganizationId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserRoleVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.Delete(OrganizationId);
            return new ApiResponse<UserRoleVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpPut]
        public async Task<ApiResponse<UserRoleVM>> UpdateRole(UserRoleVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserRoleVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.Update(model);
            return new ApiResponse<UserRoleVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

    }
}
