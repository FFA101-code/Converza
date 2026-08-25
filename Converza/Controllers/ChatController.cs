using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using AngleSharp.Network;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Converza.Services;
using ViewModels.Common;
using ViewModels.Ticket;
using Converza.Common;
using ChatModule.Common;
using ChatModule.Constants;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
   [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IGenericRepository<MessageViewModel> chatRepository;
        private readonly IGenericRepository<ConversationVM> subConversationRepo;
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IConversationsCountRepository conversationsCountRepository;

        public ChatController(IGenericRepository<ConversationVM> subConversationRepo, IOptions<AppSettings> appSettings,
                              IGenericRepository<MessageViewModel> chatRepository, IConversationsCountRepository conversationsCountRepository)
        {
            this.subConversationRepo = subConversationRepo;
            this._appSettings = appSettings;
            this.chatRepository = chatRepository;
            this.conversationsCountRepository = conversationsCountRepository;
        }

        #region  Conversation       

        [HttpGet]
        public async Task<ApiResponse<List<MessageViewModel>>> GetConversationByGroupId(long groupId, string groupName)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<List<MessageViewModel>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var chats = await chatRepository.List();
            chats = chats.Where(x => x.GroupId == groupId).ToList();
            return new ApiResponse<List<MessageViewModel>>() { Id = (int)groupId, IsSuccess = chats.Count() > 0 ? true : false, Message = chats.Count() > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = chats.ToList() };
        }

       
        [HttpPut]
        public async Task<ApiResponse<ConversationVM>> UpdateConversationStatus(string conversationUId, int status)
        {
            try
            {
                if (!TokenValidator.IsValidToken(Request))
                {
                    return new ApiResponse<ConversationVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
                }

                if (!string.IsNullOrEmpty(conversationUId) && status > 0)
                {
                    MessageViewModel conversation = new MessageViewModel();
                    conversation.ConversationUid = conversationUId;
                    conversation.Status = status;

                    int result = await chatRepository.Update(conversation);

                    if (result > 0)
                    {
                        return new ApiResponse<ConversationVM>() { IsSuccess = true, Message = ApiMessages.ConversationStatusUpdatedSuccess, Result = null };
                    }
                    else
                    {
                        return new ApiResponse<ConversationVM>() { IsSuccess = false, Message = ApiMessages.ConversationStatusUpdatedFailed, Result = null };
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
            return new ApiResponse<ConversationVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null };
        }


        [HttpGet]
        public async Task<ApiResponse<List<ConversationsCountVM>>> GetConversationsCount(long userId, bool isAdmin) 
        {
            // Code Query: Why this method does not have authentication


            List<ConversationsCountVM> Listchats = null;
            
            Listchats = await conversationsCountRepository.ListWithFilter(userId, isAdmin);
            if (Listchats.Count > 0)
            {
                return new ApiResponse<List<ConversationsCountVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = Listchats };
            }
            else
            {
                List<MessageViewModel> Listchatss = new List<MessageViewModel>();
                return new ApiResponse<List<ConversationsCountVM>>() { IsSuccess = false, Message = ApiMessages.Failure, Result = Listchats };
            }

        }

        private void AddErrorCode(List<MessageViewModel> Listchats)
        {
            if (Listchats.Count < 1)
            {
                Listchats.Add(new MessageViewModel
                {
                    ErrorCode = ChatErrorCode001
                });
            }
        }

        private enum ConversationStatus
        {
            Assigned = 1,
            Resolved = 2,
            Reopened = 3
        }

        private string ChatErrorCode001 = "001";
        private string ChatErrorCode002 = "002";

        [HttpGet]
        public async Task<PagedResponse<List<MessageViewModel>>> GetConversations([FromQuery] PaginationFilter filter)
        {
            // TODO: Move filteration logic at the repository or database query level

            // Status field definition
            // 1 = assigned
            // 2 = resolved
            // 3 = reopened

            // Following statuses are passed from front end to show which tab is clicked
            // NEW = "0";
            // ASSIGNED = "1";
            // ALL_ASSIGNED = "3";
            // RESOLVED = "2";

            List<MessageViewModel> Listchats = null;

            if (filter.IsAdmin) 
            {
                Listchats = (List<MessageViewModel>)await chatRepository.List(); // Get all conversations

                if (filter.Status == (int)ConversationStatus.Assigned) // For assigned conversations to agent
                {
                    Listchats = Listchats.Where(x => x.Status == filter.Status && x.FromUserId == filter.AgentId).ToList();
                    AddErrorCode(Listchats);
                }
                else // Return all conversations against the status, Change filter from reopened to assigned
                {
                    Listchats = Listchats.Where(x => x.Status == (filter.Status == (int)ConversationStatus.Reopened ? (int)ConversationStatus.Assigned : filter.Status)).ToList();
                    AddErrorCode(Listchats);
                }
            }
            else // Agent logic
            {
                Listchats = await chatRepository.ListWithFilter(filter.AgentId);

                // logic to determine conversation status
                Boolean IsResolved = filter.Status == (int)ConversationStatus.Reopened ? false : filter.Status == (int)ConversationStatus.Resolved ? true : false;

                if (filter.Status == (int)ConversationStatus.Reopened) // for reopened case
                {
                    //Listchats = Listchats.Where(x => x.Status == filter.Status && x.GroupId > 0 && x.IsResolved == false).ToList(); // Original line of code
                    Listchats = Listchats.Where(x => x.Status == (filter.Status == (int)ConversationStatus.Reopened ? (int)ConversationStatus.Assigned : filter.Status) && x.GroupId > 0 && x.IsResolved == false).ToList();
                    AddErrorCode(Listchats);
                }
                else // otherwise status
                {
                    if(filter.Status == 1)
                    {
                        Listchats = Listchats.Where(x => x.Status == filter.Status && (x.FromUserId == filter.AgentId || x.FromUserId == 0) && x.IsResolved == IsResolved).ToList();
                    }
                    else
                    {
                        Listchats = Listchats.Where(x => x.Status == filter.Status && x.IsResolved == IsResolved).ToList();
                    }

                    AddErrorCode(Listchats);
                }
            }

            if (Listchats[0].ErrorCode == ChatErrorCode001) // For not found 
            {
                var pagedReponses = CreatePagedReponse<List<MessageViewModel>>(new List<MessageViewModel>(), null, 0);
                pagedReponses.Message = ApiMessages.NotFound;
                return pagedReponses;
            }
            else if (Listchats.Count > 0) // For creating paged result
            {
                var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);
                var pagedData = Listchats.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var totalRecords = Listchats.Count();
                var totalPages = ((double)totalRecords / (double)validFilter.PageSize);

                var pagedReponse = CreatePagedReponse<List<MessageViewModel>>(pagedData, validFilter, totalRecords);
                pagedReponse.Message = ApiMessages.Success;
                return pagedReponse;
            }
            else  // For something went wrong scenario
            {
                var pagedReponses = CreatePagedReponse<List<MessageViewModel>>(new List<MessageViewModel>(), null, 0);
                pagedReponses.Message = ApiMessages.Failure;
                pagedReponses.IsSuccess = false;
                return pagedReponses;
            }
        }

        [HttpGet]
        public async Task<PagedResponse<List<ConversationVM>>> GetConversationsByUId([FromQuery] PaginationFilter filter)
        {
            var chats = await subConversationRepo.ListWithFilter(filter.conversationUId);
           
            if (filter.AgentId > 0)
            {
                var chatByAgent = chats.Where(x => x.ToUserId == filter.AgentId).LastOrDefault();
                if (chatByAgent == null)
                {
                    chats = chats;
                }
                else
                {
                    chatByAgent.Id++;
                    chats = chats.Where(x => x.Id <= chatByAgent.Id).ToList();
                }
            }

            if (chats[0].ErrorCode == ChatErrorCode001)
            {
                chats[0].ErrorCode = string.Empty;
                var pagedReponses = CreatePagedReponse<List<ConversationVM>>(new List<ConversationVM>(), null, 0);
                pagedReponses.Message = ApiMessages.NotFound;
                pagedReponses.IsSuccess = true;
                return pagedReponses;

            }
            else if (chats.Count > 0)
            {
                var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);
                var pagedData = chats.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var totalRecords = chats.Count();
                var totalPages = ((double)totalRecords / (double)validFilter.PageSize);

                var pagedReponse = CreatePagedReponse<List<ConversationVM>>(pagedData, validFilter, totalRecords);
                pagedReponse.Message = ApiMessages.Success;
                return pagedReponse;
            }
            else
            {
                var pagedReponses = CreatePagedReponse<List<ConversationVM>>(new List<ConversationVM>(), null, 0);
                pagedReponses.Message = ApiMessages.Failure;
                pagedReponses.IsSuccess = false;
                return pagedReponses;
            }
        }

        [HttpGet]
        public async Task<PagedResponse<List<ConversationVM>>> GetCustomerConversationsByUId([FromQuery] CustomerFilter filter)
        {
            var chats = await subConversationRepo.ListWithFilter(filter.conversationUId);
            chats = chats.Where(x => x.SendToCustomer || x.Type == ConversationTypes.WelcomeMessage).ToList();

            if (filter.CustomerId > 0 && chats.Count > 0 && (chats[0].ErrorCode != ChatErrorCode001 || chats[0].ErrorCode != ChatErrorCode002))
            {
                chats = chats.Where(x => x.CustomerId == filter.CustomerId).ToList();
            }
            
            if (chats[0].ErrorCode == ChatErrorCode001)
            {
                var pagedReponses = CreateCustomerPagedReponse<List<ConversationVM>>(new List<ConversationVM>(), null, 0);
                pagedReponses.Message = ApiMessages.NotFound;
                pagedReponses.IsSuccess = true;
                return pagedReponses;
            }
            else if(chats.Count > 0)
            {
                var validFilter = new CustomerFilter(filter.PageNumber, filter.PageSize);
                var pagedData = chats.Skip((validFilter.PageNumber - 1) * validFilter.PageSize).Take(validFilter.PageSize).ToList();
                var totalRecords = chats.Count();
                var totalPages = ((double)totalRecords / (double)validFilter.PageSize);

                var pagedReponse = CreateCustomerPagedReponse<List<ConversationVM>>(pagedData, validFilter, totalRecords);
                pagedReponse.Message = ApiMessages.Success;
                pagedReponse.IsSuccess = true;
                return pagedReponse;
            }
            else
            {
                var pagedReponses = CreateCustomerPagedReponse<List<ConversationVM>>(new List<ConversationVM>(), null, 0);
                pagedReponses.Message = ApiMessages.Failure;
                pagedReponses.IsSuccess = false;
                return pagedReponses;
            }

        }

        [HttpGet]
        public async Task<ApiResponse<List<ConversationVM>>> GetCustomerAllConversationsByUId(string conversationUId)
        {
            var chats = await subConversationRepo.ListWithFilter(conversationUId);
            chats = chats.Where(x => x.SendToCustomer || x.Type == ConversationTypes.WelcomeMessage).ToList();

            if (chats[0].ErrorCode == ChatErrorCode001)
            {
                return new ApiResponse<List<ConversationVM>>() { IsSuccess = true, Message = ApiMessages.NotFound, Result = new List<ConversationVM>() };
            }
            else if (chats.Count > 0)
            {
                return new ApiResponse<List<ConversationVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = chats };
            }
            else
            {
                return new ApiResponse<List<ConversationVM>>() { IsSuccess = false, Message = ApiMessages.Failure, Result = new List<ConversationVM>() };
            }
        }
        #endregion

        [DisableRequestSizeLimit]
        [HttpPost]
        public async Task<ApiResponse<List<UploadDocumentsVM>>> UploadFiles(string conversationUId, List<IFormFile> files)
        {
            Aws3Services aws3Services = new Aws3Services(_appSettings.Value.AwsS3AccessKey, _appSettings.Value.AwsS3SecretKey, _appSettings.Value.AwsS3BucketName);
            
            var uploadDocumentsList = await aws3Services.UploadFileAsync(files, conversationUId);            
            if (uploadDocumentsList.Count() > 0)
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = uploadDocumentsList.ToList() };
            }
            else
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null };
            }       
        }

        [DisableRequestSizeLimit]
        [HttpPost]
        public async Task<ApiResponse<List<UploadDocumentsVM>>> UploadFilesNew(string conversationUId, List<IFormFile> files, string tempChatId)
        {
            Aws3Services aws3Services = new Aws3Services(_appSettings.Value.AwsS3AccessKey, _appSettings.Value.AwsS3SecretKey, _appSettings.Value.AwsS3BucketName);

            var uploadDocumentsList = await aws3Services.UploadFileAsyncNew(files, conversationUId, tempChatId);
            if (uploadDocumentsList.Count() > 0)
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = uploadDocumentsList.ToList() };
            }
            else
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null };
            }
        }

        [DisableRequestSizeLimit]
        [HttpPost]
        public async Task<ApiResponse<List<UploadDocumentsVM>>> UploadFiles_IOS(List<IFormFile> files)
        {
            Request.Headers.TryGetValue("conversationUId", out StringValues cId);

            Aws3Services aws3Services = new Aws3Services(_appSettings.Value.AwsS3AccessKey, _appSettings.Value.AwsS3SecretKey, _appSettings.Value.AwsS3BucketName);

            var uploadDocumentsList = await aws3Services.UploadFileAsync(files, cId);
            if (uploadDocumentsList.Count() > 0 && uploadDocumentsList[0].ErrorCode==1)
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = uploadDocumentsList.ToList() };
            }
            else if (uploadDocumentsList[0].ErrorCode == 2)
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = true, Message = ApiMessages.FileHasNoDataToUpload, Result = null };
            }
            else
            {
                return new ApiResponse<List<UploadDocumentsVM>>() { IsSuccess = false, Message = ApiMessages.ErrorOccuredWhileUploadingFiles, Result = null };
            }

        }

        [HttpGet]
        public async Task<ApiResponse<string>> DownloadFile(string fileName)
        {
            try
            {
                // Get path for request
                string path = await CommonFunctions.GetPreSignedUrl(fileName, _appSettings.Value.AwsS3AccessKey, _appSettings.Value.AwsS3SecretKey, _appSettings.Value.AwsS3BucketName);
                if (!string.IsNullOrEmpty(path))
                {
                    return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = path };
                }
                else
                {
                    return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.Failure, Result = "" };
                }
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if (amazonS3Exception.ErrorCode != null && (amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                    amazonS3Exception.ErrorCode.Equals("InvalidSecurity")))
                {
                    throw new Exception(ApiMessages.CheckAwsCredentials);
                }
                else
                {
                    throw new Exception(amazonS3Exception.Message);
                }
            }
        }

        #region Helper Methods

        public static PagedResponse<T> CreatePagedReponse<T>(T pagedData, PaginationFilter validFilter, int totalRecords)
        {
            if (validFilter != null)
            {
                var respose = new PagedResponse<T>(pagedData, validFilter.PageNumber, validFilter.PageSize);
                var totalPages = ((double)totalRecords / (double)validFilter.PageSize);
                int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
                respose.TotalPages = roundedTotalPages;
                respose.TotalRecords = totalRecords;
                return respose;
            }
            else
            {
                var respose = new PagedResponse<T>(pagedData, 0, 0);
                return respose;
            }
        }
        public static PagedResponse<T> CreateCustomerPagedReponse<T>(T pagedData, CustomerFilter validFilter, int totalRecords)
        {
            if (validFilter != null)
            {
                var respose = new PagedResponse<T>(pagedData, validFilter.PageNumber, validFilter.PageSize);
                var totalPages = ((double)totalRecords / (double)validFilter.PageSize);
                int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
                respose.TotalPages = roundedTotalPages;
                respose.TotalRecords = totalRecords;
                return respose;
            }
            else
            {
                var respose = new PagedResponse<T>(pagedData, 0, 0);
                return respose;
            }
        }

        #endregion



    }


}


