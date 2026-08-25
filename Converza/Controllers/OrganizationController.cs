using AngleSharp.Network;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;
using Converza.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationRepository _organizationRepository;
        public OrganizationController(IOrganizationRepository _organizationRepositor)
        {
            this._organizationRepository = _organizationRepositor;
        }

        [HttpPost]
        public async Task<ApiResponse<OrganizationVM>> AddOrganization(OrganizationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            return await _organizationRepository.AddOrganization(model) switch
            {
                1 => new ApiResponse<OrganizationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                2 => new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.FailedToSaveData, Result = null },
                3 => new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
        }

        [HttpGet]
        public async Task<ApiResponse<OrganizationVM>> GetOrganization()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");
            var data = await _organizationRepository.GetOrganization(orgId);

            return data.ErrorCode switch
            {
                1 => new ApiResponse<OrganizationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = data },
                2 => new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound, Result = null },
                3 => new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
        }

       [HttpPut]
        public async Task<ApiResponse<OrganizationVM>> UpdateOrganization(OrganizationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _organizationRepository.UpdateOrganization(model);

            return data switch
            {
                1 => new ApiResponse<OrganizationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                2 => new ApiResponse<OrganizationVM>() { IsSuccess = true, Message = ApiMessages.FailedToUpdateData, Result = null },
                3 => new ApiResponse<OrganizationVM>() { IsSuccess = true, Message = ApiMessages.NoDataFound, Result = null },
                _ => new ApiResponse<OrganizationVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
        }

    }
}
