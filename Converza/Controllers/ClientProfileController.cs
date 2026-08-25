using ChatModule.Common;
using ChatModule.Constants;
using DataAccessLayer.CommonFunctions;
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
using ViewModels.Customers;
namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class ClientProfileController : ControllerBase
    {
        private readonly IGenericRepository<CustomerVM> _customerRepository;
        private readonly IGenericRepository<MessageViewModel> _conversationRepository;
        private readonly IGenericRepository<ConversationVM> _subConversationRepository;
        public ClientProfileController(IGenericRepository<CustomerVM> customerRepository, 
                                       IGenericRepository<MessageViewModel> conversationRepository, 
                                       IGenericRepository<ConversationVM> subConversationRepository)
        {
            this._customerRepository = customerRepository;
            this._conversationRepository = conversationRepository;
            this._subConversationRepository = subConversationRepository;
        }

        [HttpGet]
        public async Task<ApiResponse<CustomerVM>> GetCientInfo(string searchBy)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<CustomerVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var clientInfo = await _customerRepository.FirstWithFilter(searchBy);
            return new ApiResponse<CustomerVM>() { IsSuccess = clientInfo.Id > 0 ? true : false, Message = clientInfo.Id > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = clientInfo };
        }
        
        [HttpPost]
        public async Task<ApiResponse<CustomerVM>> SaveClientInfo(CustomerVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<CustomerVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var result = await _customerRepository.Insert(model);
            return new ApiResponse<CustomerVM>() { IsSuccess = result > 0 ? true : false, Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure, Id = result };
        }
        
        [HttpPut]
        public async Task<ApiResponse<CustomerVM>> UpdateClientInfo(CustomerVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<CustomerVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var result = await _customerRepository.Update(model);
            return new ApiResponse<CustomerVM>() { IsSuccess = result > 0 ? true : false, Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = model };
        }
        
        [HttpGet]
        public async Task<ApiResponse<List<ConversationVM>>> GetClientPreviousChat(long clientId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<ConversationVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var conversationUid = _conversationRepository.FirstWithFilter(clientId).Result.ConversationUid;
            if (conversationUid == null)
                return new ApiResponse<List<ConversationVM>>() { IsSuccess = false, Message = ApiMessages.NoPreviousChat, Result = null }; 
            
            var chats = await _subConversationRepository.ListWithFilter(conversationUid);
            chats = chats.Where(x => x.SendToCustomer || x.Type == ConversationTypes.WelcomeMessage).ToList();
            return new ApiResponse<List<ConversationVM>>() { IsSuccess = chats.Count() > 0 ? true : false, Message = chats.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = chats.ToList() };
        }

        [HttpGet]
        public async Task<ApiResponse<CustomerVM>> GetCustomerById(long Id)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<CustomerVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired};
            }

            var clientInfo = await _customerRepository.FirstWithFilter(Id);
            return new ApiResponse<CustomerVM>() { IsSuccess = clientInfo.Id > 0 ? true : false, Message = clientInfo.Id > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = clientInfo };
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResponse<RemoteCallerInfoVM>> GetRemoteCallerInfo()
        {
            var ipAddress = Request.HttpContext.Connection.RemoteIpAddress;
            var data=await CommonFunctions.GetCallerInfo(ipAddress.ToString());
            return new ApiResponse<RemoteCallerInfoVM>() { IsSuccess = data!=null ? true : false, Message = data !=null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        // Client profile logout method
        [HttpPut]
        public async Task<ApiResponse<CustomerVM>> LogoutClient(int customerId)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<CustomerVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            CustomerVM model = new CustomerVM
            {
                Id = customerId,
                Mobiletoken = "valid"
            };

            var result = await _customerRepository.Update(model);
            return new ApiResponse<CustomerVM>() { IsSuccess = result > 0 ? true : false, Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = model };
        }

    }
}
