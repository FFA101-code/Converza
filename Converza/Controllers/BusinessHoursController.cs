using AngleSharp.Network;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class BusinessHoursController :ControllerBase
    {
        private readonly IBusinessHoursRepository _businessHoursRepository;
        public BusinessHoursController(IBusinessHoursRepository businessHoursRepository)
        {
            this._businessHoursRepository = businessHoursRepository;
        }

        [HttpGet]
        public async Task<ApiResponse<VaildBusinessHourVM>> IsValidBusinessHour(string utcTimeDate, int dayIndex)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<VaildBusinessHourVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            var result = await _businessHoursRepository.IsValidBusinessHour(utcTimeDate, dayIndex);
            return new ApiResponse<VaildBusinessHourVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = result };
            
        }

        [HttpPost]
        public async Task<ApiResponse<BusinessVM>> AddBusinessHours(BusinessVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<BusinessVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            return await _businessHoursRepository.AddBusinessHours(model) switch
            {
                0 => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null },
                1 => new ApiResponse<BusinessVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                2 => new ApiResponse<BusinessVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
            
        }
        
        [HttpPut]
        public async Task<ApiResponse<BusinessVM>> UpdateBusinessHours(BusinessVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<BusinessVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            return await _businessHoursRepository.UpdateBusinessHours(model) switch
            {
                0 => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null },
                1 => new ApiResponse<BusinessVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                2 => new ApiResponse<BusinessVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
            
        }

        [HttpGet]
        public async Task<ApiResponse<BusinessVM>> GetBusinessHoursForWidget()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<BusinessVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            var data = await _businessHoursRepository.GetBusinessHoursForWidget();

            return new ApiResponse<BusinessVM>() { IsSuccess = data!=null?true:false, Message = data != null ? ApiMessages.Success: ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<BusinessVM>>> GetAllBusinessHours()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<BusinessVM>>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            var data = await _businessHoursRepository.GetAllBusinessHours();
            return new ApiResponse<List<BusinessVM>>() { IsSuccess = data.Count>0 ? true : false, Message = data.Count>0 ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpPut]
        public async Task<ApiResponse<BusinessVM>> UpdateBusinessHourStatus(int BusinessId, bool Is_Active)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<BusinessVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            return await _businessHoursRepository.UpdateBusinessHourStatus(BusinessId, Is_Active) switch
            {
                0 => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null },
                1 => new ApiResponse<BusinessVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<BusinessVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };

        }
        
    }
}
