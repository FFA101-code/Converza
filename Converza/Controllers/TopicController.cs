using AngleSharp.Network;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class TopicController : ControllerBase
    {
        private readonly ITopicsRepository _topicRepository;
        public TopicController(ITopicsRepository topicRepository)
        {
            this._topicRepository = topicRepository;
        }

        [HttpPost]
        public async Task<ApiResponse<TopicsVM>> AddTopic(TopicsVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _topicRepository.AddTopic(model);
            return await _topicRepository.AddTopic(model) switch
            {
                0 => new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null },
                1 => new ApiResponse<TopicsVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
        }

        [HttpGet]
        public async Task<ApiResponse<TopicsVM>> GetTopicById(long topicId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _topicRepository.GetTopicById(topicId);
            return new ApiResponse<TopicsVM>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<TopicsVM>>> GetAllTopics()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<TopicsVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _topicRepository.GetAllTopics();
            return new ApiResponse<List<TopicsVM>>() { IsSuccess = data.Count > 0 ? true : false, Message = data.Count > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }       

        [HttpPut]
        public async Task<ApiResponse<TopicsVM>> UpdateTopicStatus(long topicId, bool IsActive)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _topicRepository.UpdateTopicStatus(topicId, IsActive);
            if (data)
            {
              return new ApiResponse<TopicsVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null };
            }
            else
            {
                return new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null };
            }

        }

        [HttpPut]
        public async Task<ApiResponse<TopicsVM>> UpdateTopic(TopicsVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            return await _topicRepository.UpdateTopic(model) switch
            {
                0 => new ApiResponse<TopicsVM>() { IsSuccess = true, Message = ApiMessages.NoDataFound, Result = null },
                1 => new ApiResponse<TopicsVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<TopicsVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };
        }

        [HttpGet]
        public async Task<ApiResponse<TopicsDetailVM>> GetTopicsByConversationUId(string conversationUId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<TopicsDetailVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _topicRepository.GetTopicsByUID(conversationUId);
            if (data.TopicList.Count > 0 && data.TopicList[0].ErrorCode== 1)
            {
                return new ApiResponse<TopicsDetailVM>() { IsSuccess = true, Message =  ApiMessages.Success, Result = data };
            }
            else if (data.TopicList[0].ErrorCode == 2)
            {
                data.TopicList = new List<TopicList>();
                return new ApiResponse<TopicsDetailVM>() { IsSuccess = true , Message = ApiMessages.NoDataFound, Result = data };
            }
            else
            {
                data.TopicList = new List<TopicList>();
                return new ApiResponse<TopicsDetailVM>() { IsSuccess =false, Message = ApiMessages.ErrorFetchingData, Result = data };
            }
        }
        
    }
}
