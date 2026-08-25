using ChatModule.Common.ChatHub_Helpers;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]    
    public class ChatHubController : ControllerBase
    {
        private readonly IOptions<AppSettings> _appSettings;
        private readonly ICustomRepository _customRepository;
        public ChatHubController(ICustomRepository customRepository)
        {
            this._customRepository = customRepository;
        }

        [HttpGet]
        public async Task<ApiResponse<string>> GetAccessToken(string ChannelId) 
        {
            string token = await _customRepository.GetToken(ChannelId);

            if (!string.IsNullOrEmpty(token) && token != "01")
            {
                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = token };
            }
            else if (token == "01")
            {
                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.InvalidChannelId, Result = "" };
            }
            else 
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = "" };
            }
               
        }
    }
}
