using ChatModule.Common;
using ChatModule.Constants;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.CommonRepository;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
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
    public class UserManagementController : ControllerBase
    {
        private readonly IUserMasterRepository _userMasterRepository;
        private readonly IGenericRepository<UserGroupVM> genericUserGroupRepository;
        private readonly IGenericRepository<UserRoleMappingVM> genericUserRoleMappingRepository;
        private readonly IGenericRepository<GroupUserMappingVM> genericUserGroupMappingRepository;
        private readonly IGenericRepository<UsersGroupVM> genericUsersGroupRepository;
        private readonly IGroupAgentsRepository groupAgentsRepository;
        
        
        public UserManagementController( IGenericRepository<UserGroupVM> genericUserGroupRepository, IGenericRepository<GroupUserMappingVM> genericUserGroupMappingRepository,
            IGenericRepository<UserRoleMappingVM> genericUserRoleMappingRepository, IUserMasterRepository userMasterRepository, 
            IGenericRepository<UsersGroupVM> genericUsersGroupRepository, IGroupAgentsRepository groupAgentsRepository)
        {
           
            this.genericUserGroupRepository = genericUserGroupRepository;
            this.genericUserGroupMappingRepository = genericUserGroupMappingRepository;  
            this.genericUserRoleMappingRepository = genericUserRoleMappingRepository;
            this._userMasterRepository = userMasterRepository;
            this.genericUsersGroupRepository = genericUsersGroupRepository;
            this.groupAgentsRepository = groupAgentsRepository;
         }

        #region User APIs -old
        [HttpPost]
        public async Task<ApiResponse<UserMasterVM>> SaveUser(UserMasterVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserMasterVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _userMasterRepository.Insert(model);
            return new ApiResponse<UserMasterVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null,Id=data };
        }

        [HttpGet]
        public async Task<ApiResponse<UserMasterVM>> GetUserById(long UserId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserMasterVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _userMasterRepository.GetById(UserId);
            return new ApiResponse<UserMasterVM>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<UserMasterVM>>> GetAllUser(bool isActive)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserMasterVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }
           
            var data = await _userMasterRepository.List();
            
            return new ApiResponse<List<UserMasterVM>>() { IsSuccess = data.Count() > 0 ? true : false, Message = data.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpDelete]
        public async Task<ApiResponse<UserMasterVM>> DeleteUserById(long userId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserMasterVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _userMasterRepository.Delete(userId);
            return new ApiResponse<UserMasterVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpPut]
        public async Task<ApiResponse<UserMasterVM>> UpdateUser(UserMasterVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserMasterVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _userMasterRepository.Update(model);
            return new ApiResponse<UserMasterVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        #endregion

        #region Group APIs 
       
        [HttpGet]
        public async Task<ApiResponse<UsersGroupVM>> GetGroupByUser(long userId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UsersGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var data = await genericUsersGroupRepository.FirstWithFilter(userId);
            return new ApiResponse<UsersGroupVM>() { IsSuccess = data.groupsList != null ? true : false, Message = data.groupsList != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }
        
        [HttpPost]
        public async Task<ApiResponse<UserGroupVM>> SaveGroup(UserGroupVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupRepository.Insert(model);
            return new ApiResponse<UserGroupVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpGet]
        public async Task<ApiResponse<UserGroupVM>> GetGroupById(long UserGroupId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupRepository.FirstWithFilter(UserGroupId);
            return new ApiResponse<UserGroupVM>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<UserGroupVM>>> GetAllGroups(bool isActive)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserGroupVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupRepository.List();
            if (isActive)
                data = data.Where(x => x.IsActive == true);

            return new ApiResponse<List<UserGroupVM>>() { IsSuccess = data.Count() > 0 ? true : false, Message = data.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpDelete]
        public async Task<ApiResponse<UserGroupVM>> DeleteGroupById(long UserGroupId)
        {
            if(TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var data = await genericUserGroupRepository.Delete(UserGroupId);
            return new ApiResponse<UserGroupVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpPut]
        public async Task<ApiResponse<UserGroupVM>> Updategroup(UserGroupVM model)
        {
            if (TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var data = await genericUserGroupRepository.Update(model);
            return new ApiResponse<UserGroupVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }


        #endregion

        #region User Role APis

        [HttpGet]
        public async Task<ApiResponse<List<UserRoleMappingVM>>> GetAllRoles()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserRoleMappingVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserRoleMappingRepository.List();
            return new ApiResponse<List<UserRoleMappingVM>>() { IsSuccess = data.Count() > 0 ? true : false, Message = data.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpGet]
        public async Task<ApiResponse<List<UserRoleMappingVM>>> GetUserRoleByUserId(long userId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<UserRoleMappingVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserRoleMappingRepository.ListWithFilter(userId);
            return new ApiResponse<List<UserRoleMappingVM>>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpPost]
        public async Task<ApiResponse<UserRoleMappingVM>> SaveUserRoleMapping(List<UserRoleMappingVM> model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<UserRoleMappingVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserRoleMappingRepository.InsertRange(model);
            return new ApiResponse<UserRoleMappingVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null, Id = data };
        }

        #endregion

        #region User Group APIs
        [HttpGet]
        public async Task<ApiResponse<List<GroupUserMappingVM>>> GetAllUsers()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<GroupUserMappingVM>> { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupMappingRepository.List();
            return new ApiResponse<List<GroupUserMappingVM>>() { IsSuccess = data.Count() > 0 ? true : false, Message = data.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data.ToList() };
        }

        [HttpPost]
        public async Task<ApiResponse<GroupUserMappingVM>> SaveUsers(GroupUserMappingVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<GroupUserMappingVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupMappingRepository.Insert(model);
            return new ApiResponse<GroupUserMappingVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpPut]
        public async Task<ApiResponse<GroupUserMappingVM>> UpdateUsers(GroupUserMappingVM model)
        {
            CommonFunctions.WriteRequestLog(RequestLogMessages.UpdateUser1, "Just Entered");

            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<GroupUserMappingVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupMappingRepository.Update(model);

            CommonFunctions.WriteRequestLog(RequestLogMessages.UpdateUser2, "Data: "+ data);

            return new ApiResponse<GroupUserMappingVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }

        [HttpGet]
        public async Task<ApiResponse <List<GroupUserMappingVM>>> GetUserGroupById(long groupId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<GroupUserMappingVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await genericUserGroupMappingRepository.ListWithFilter(groupId);
            return new ApiResponse<List<GroupUserMappingVM>>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<GroupAgentsVM>>> GetAgentsByGroupId(long groupId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<GroupAgentsVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await groupAgentsRepository.ListWithFilter(groupId);
            return new ApiResponse<List<GroupAgentsVM>>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<GroupAgentsVM>>> GetFilteredAgents(long groupId, long userId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<GroupAgentsVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await groupAgentsRepository.ListWithFilter(groupId, userId);
            return new ApiResponse<List<GroupAgentsVM>>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        /* Code Query: Not sure why this code is commented
            [HttpPost]
            public async Task<ApiResponse<UserGroupMappingVM>> SaveUserGroupMapping(List<GroupUserMappingVM> model)
            {
                if (!JWTService.ValidateToken(Request.Headers[HeaderNames.Authorization].ToString().Replace("Bearer ", "")))
                {
                    return new ApiResponse<UserGroupMappingVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
                }
                var data = await genericUserGroupMappingRepository.InsertRange(model);

                return new ApiResponse<UserGroupMappingVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
            }
        */
        [HttpPost]
        public async Task<ApiResponse<string>> ChangePassword(ChangePasswordVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<string> { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _userMasterRepository.ChangePassword(model);
            return new ApiResponse<string>() { IsSuccess =data, Message = data==true? ApiMessages.Success : ApiMessages.Failure, Result = data.ToString() };
        }
        #endregion


    }
}
