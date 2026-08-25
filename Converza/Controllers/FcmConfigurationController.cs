using AngleSharp.Network;
using DataAccessLayer.CommonRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.FCM;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class FcmConfigurationController : ControllerBase
    {
        private readonly IGenericRepository<FcmConfigurationVM> _genericRepository;
        public FcmConfigurationController(IGenericRepository<FcmConfigurationVM> genericRepository)
        {
            this._genericRepository = genericRepository;
        }

        [HttpPost]
        public async Task<ApiResponse<FcmConfigurationVM>> AddFcmConfiguration(FcmConfigurationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            return await _genericRepository.Insert(model) switch
            {
                1 => new ApiResponse<FcmConfigurationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null }
            };
        }
        
        [HttpGet]
        public async Task<ApiResponse<FcmConfigurationVM>> GetFcmConfiguration(int Id)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _genericRepository.FirstWithFilter(Id);
            if (data!=null)
            {
                return new ApiResponse<FcmConfigurationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
            }
            else
            {
                return new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null };
            }

        }

        [HttpPut]
        public async Task<ApiResponse<FcmConfigurationVM>> UpdateFcmConfiguration(FcmConfigurationVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            return await _genericRepository.Update(model) switch
            {
                1 => new ApiResponse<FcmConfigurationVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<FcmConfigurationVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null }
            };
        }

        [HttpGet]
        public async Task<ApiResponse<List<FcmConfigurationVM>>> GetAllFcmConfigurations()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<FcmConfigurationVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _genericRepository.List();
            if (data != null)
            {
                return new ApiResponse<List<FcmConfigurationVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data.ToList() };
            }
            else
            {
                return new ApiResponse<List<FcmConfigurationVM>>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null };
            }

        }

    }
}
