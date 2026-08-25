using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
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
    public class PermissionController : ControllerBase
    {
        private readonly IGenericRepository<PermissoinsVM> genericRepository;          
        private readonly IGenericRepository<AgentWiseRoleActionPermissonsVM> _AgentWiseRoleActionPermissionRepository;
        public PermissionController(IGenericRepository<PermissoinsVM> genericRepository,
            IGenericRepository<AgentWiseRoleActionPermissonsVM> _AgentWiseRoleActionPermissionRepository,IGenericRepository<PermissoinsVM> actionRepository)
        {
            this.genericRepository = genericRepository;           
            this._AgentWiseRoleActionPermissionRepository = _AgentWiseRoleActionPermissionRepository;
        }

        #region Role Action APIs

        [HttpGet]
        public async Task<ApiResponse<PermissoinsVM>> GetAllActions()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<PermissoinsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.FirstWithFilter(null);
            return new ApiResponse<PermissoinsVM>() { IsSuccess = data!=null ? true : false, Message = data != null? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }
        
        [HttpGet]
        public async Task<ApiResponse<PermissoinsVM>> GetActionsByRoleId(long RoleId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<PermissoinsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.FirstWithFilter(RoleId);
            return new ApiResponse<PermissoinsVM>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }
        
        [HttpPost]
        public async Task<ApiResponse<PermissoinsVM>> SaveRoleActionMapping(PermissoinsVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<PermissoinsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }
            
            var data = await genericRepository.Insert(model);
            return new ApiResponse<PermissoinsVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null, Id = data };
        }
        
        [HttpPut]
        public async Task<ApiResponse<PermissoinsVM>> UpadteRole(PermissoinsVM model) 
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<PermissoinsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericRepository.Update(model);
            return new ApiResponse<PermissoinsVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null, Id = data };
        }
        
        [HttpPost]
        public async Task<ApiResponse<PermissoinsVM>> RemoveActions(List<PermissoinsVM> model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<PermissoinsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            //var data = await genericRepository.DeleteRange(model); // Code Query: Explaination required.

            return new ApiResponse<PermissoinsVM>() {};
        }

        #endregion

        #region Role Action Permissions
        [HttpGet]
        public async Task<ApiResponse<List<AgentWiseRoleActionPermissonsVM>>> GetRoleActionsPermissionsByUserId(long UserId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<AgentWiseRoleActionPermissonsVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _AgentWiseRoleActionPermissionRepository.ListWithFilter(UserId);
            return new ApiResponse<List<AgentWiseRoleActionPermissonsVM>>() { IsSuccess = data.Count > 0 ? true : false, Message = data.Count > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }
        #endregion

    }
}
