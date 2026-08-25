using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IO;
using System;
using Converza.Services;
using System.Net;
using System.Threading.Tasks;
using DataAccessLayer.Models;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;
using DataAccessLayer.CommonRepository;
using ViewModels.ChatHubViewModels;
using Converza.Fb_Chat_Models;
using DataAccessLayer.CommonFunctions;
using ChatModule.Services;
using static DataAccessLayer.CommonFunctions.CommonFunctions;
using Converza.Common;
using ViewModels.Common;
using DataAccessLayer.Repositories;

namespace Converza.Controllers
{
    // Code Query: Method level explaination required
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]

    public class FacebookController : ControllerBase
    {
        private readonly IFacebookService _facebookService;
        private readonly IFacebookPageRepository _fbPagesRepository;
        private readonly IGenericRepository<ChannelVM> _channelRepository;

        public FacebookController(IFacebookService facebookService, IFacebookPageRepository fbPagesRepository,
                                  IGenericRepository<ChannelVM> channelRepository)
        {
            _facebookService = facebookService;
            _fbPagesRepository = fbPagesRepository;
            _channelRepository = channelRepository;
        }

        [AllowAnonymous]
        [HttpGet]
        public string Webhook(
        [FromQuery(Name = "hub.mode")] string mode,
        [FromQuery(Name = "hub.challenge")] string challenge,
        [FromQuery(Name = "hub.verify_token")] string verify_token)
        {
            if (verify_token.Equals(CommonFunctions.FacebookVerificationToken)) 
            {
                return challenge;
            }
            else
            {
                return "";
            }
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Webhook([FromBody] dynamic requestBody)
        {
            try
            {
                WriteRequestLog("Facebook Webhook Request", requestBody.ToString());

                var myJsonResponse = requestBody.ToString().Replace("ValueKind = Object : ", "").Trim();
                if (myJsonResponse != null)
                {
                    var tasks = new[]
                    {
                        await Task.Run(() => _facebookService.ReceiveMessageFromFacebook(myJsonResponse))
                    };

                    return Ok();
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception exception)
            {
                WriteErrorLog("Facebook Webhook Exception", exception);
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> FacebookAuth(FbPageVM model)
        {
            try
            {
                WriteRequestLog("Facebook FacebookAuth Request", JsonConvert.SerializeObject(model));

                List<FbPageVM> FbPagesList = new List<FbPageVM>();
                List<Channel> ChannelList = new List<Channel>();
                
                using (HttpClient client = new HttpClient())
                {
                    // Make the API request
                    HttpResponseMessage response = await client.GetAsync(string.Format(ChatModule.Constants.FacebookURLs.Authentication, CommonFunctions.FacebookApiVersion, model.UserId, model.AccessToken));

                    // Make sure the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the response content
                        string content = await response.Content.ReadAsStringAsync();
                        RootObject rootObject = JsonConvert.DeserializeObject<RootObject>(content);

                        // Deserialize the JSON content into a dynamic object
                        dynamic data = JsonConvert.DeserializeObject(content);

                        WriteRequestLog(string.Format(ChatModule.Constants.FacebookURLs.Authentication, CommonFunctions.FacebookApiVersion, model.UserId, model.AccessToken), data.ToString());

                        foreach (var pageDetails in rootObject.data)
                        {
                            FbPageVM fbPage = new FbPageVM();
                            fbPage.PageId = pageDetails.id;
                            fbPage.PageName = pageDetails.name;
                            fbPage.AccessToken = pageDetails.access_token;
                            fbPage.UserId = model.UserId;
                            fbPage.CreatedBy = model.CreatedBy;
                            FbPagesList.Add(fbPage);

                            var ConfigId = _channelRepository.FirstWithFilter(pageDetails.id).Result?.ConfigId;
                            if (string.IsNullOrEmpty(ConfigId)) 
                            {
                                ChannelVM channel = new ChannelVM();
                                channel.ConfigId = pageDetails.id;
                                channel.Channelname = pageDetails.name;
                                channel.Channelsource = 1;
                                await _channelRepository.Insert(channel);
                            }

                            await LinkPageWithApp(pageDetails.access_token, pageDetails.id);

                        }

                        await _fbPagesRepository.InsertRange(FbPagesList);

                    }
                    else
                    {
                        WriteRequestLog(string.Format(ChatModule.Constants.FacebookURLs.Authentication, CommonFunctions.FacebookApiVersion, model.UserId, model.AccessToken), response.StatusCode.ToString());
                    }
                }
                return Ok();
            }
            catch (Exception exception) 
            {
                WriteErrorLog("Facebook FacebookAuth Exception", exception);
                return BadRequest();
            }           
        }

        private async Task<bool> LinkPageWithApp(string PageAccessToken, string PageId) 
        {
            WriteRequestLog("Facebook LinkPageWithApp Request", "PageAccessToken: " + PageAccessToken + " PageId: " + PageId);

            bool success = false;

            try
            {                
                var client = new HttpClient();
                string url = string.Format(ChatModule.Constants.FacebookURLs.LinkWithPage, CommonFunctions.FacebookApiVersion, PageId);

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("access_token", PageAccessToken),
                    new KeyValuePair<string, string>("subscribed_fields", "messages,messaging_optouts,messaging_payments,messaging_game_plays,messaging_feedback,messaging_postbacks,messaging_pre_checkouts,standby,messaging_customer_information,messaging_checkout_updates,inbox_labels,whatsapp_messages")
                });

                request.Content = content;

                var response = await client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                WriteRequestLog(url, responseContent);

            }
            catch (Exception exception) 
            {
                WriteErrorLog("Facebook LinkPageWithApp Exception", exception);
                success = false;
            }            
           
            return success;
        }

        [HttpGet]
        public async Task<ApiResponse<IEnumerable<FbPageVM>>> GetAllPages()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<IEnumerable<FbPageVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }
            var data = await _fbPagesRepository.List();
            return new ApiResponse<IEnumerable<FbPageVM>>() { IsSuccess = data != null ? true : false, Message = data != null ? ApiMessages.Success : ApiMessages.Failure, Result = data };
        }

        [HttpPut]
        public async Task<ApiResponse<FbPageVM>> UpdateFacebookPageStatus(int Id, bool IsActive)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<FbPageVM>() { IsSuccess = false, Message = Common.ApiMessages.TokenExpired };
            }

            return await _fbPagesRepository.UpdateFacebookPageStatus(Id, IsActive) switch
            {
                0 => new ApiResponse<FbPageVM>() { IsSuccess = false, Message = ApiMessages.Failure, Result = null },
                1 => new ApiResponse<FbPageVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = null },
                _ => new ApiResponse<FbPageVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong, Result = null }
            };

        }

        [HttpDelete]
        public async Task<ApiResponse<FbPageVM>> Delete(int Id)
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<FbPageVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            var data = await _fbPagesRepository.Delete(Id);
            return new ApiResponse<FbPageVM>() { IsSuccess = data > 0 ? true : false, Message = data > 0 ? ApiMessages.Success : ApiMessages.Failure, Result = null };
        }
    }   

}
