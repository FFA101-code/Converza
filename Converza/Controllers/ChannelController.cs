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
using ViewModels.Ticket;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class ChannelController : ControllerBase
    {
        private readonly IGenericRepository<ChannelGroupVM> _channelGroupRepository;
        public ChannelController(IGenericRepository<ChannelGroupVM> channelGroupRepository)
        {
            this._channelGroupRepository = channelGroupRepository;
        }

        [HttpGet]
        public async Task<ApiResponse<List<ChannelGroupVM>>> GetChannels()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<ChannelGroupVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var channelsList = await _channelGroupRepository.List();
            return new ApiResponse<List<ChannelGroupVM>>() { IsSuccess = channelsList.Count() > 0 ? true : false, Message = channelsList.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = channelsList.ToList() };
        }

        [HttpPost]
        public async Task<ApiResponse<List<ChannelGroupVM>>> SaveChannel(ChannelGroupVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<ChannelGroupVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var result = await _channelGroupRepository.Insert(model);
            return new ApiResponse<List<ChannelGroupVM>>() { IsSuccess = result > 0 ? true : false, Message = result > 0 ? ApiMessages.Success: ApiMessages.Failure, Result = null};
        }

        [HttpPut]
        public async Task<ApiResponse<ChannelGroupVM>> UpdateChannel(ChannelGroupVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<ChannelGroupVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var result = await _channelGroupRepository.Update(model);
            return new ApiResponse<ChannelGroupVM>() { IsSuccess = result > 0 ? true : false, Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }
       
    }
}
