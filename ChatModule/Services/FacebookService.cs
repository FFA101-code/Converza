using ChatModule.Constants;
using ChatModule.Helpers;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using DataAccessLayer.Services;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;
using ViewModels.Customers;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.Services
{
    public class FacebookService : IFacebookService
    {
        private converzaContext _dbcontext;
        private readonly ITenantService _tenantService;
        private DbOperations dbOperations;
        private string pageToken = string.Empty;
        private string pageId = string.Empty;
        private string pageName = string.Empty;
        private string channelId = string.Empty;

        CustomerChatVM customerChatVM = new CustomerChatVM();
        PrivateChat privateChat = new PrivateChat();
        string message = "";
        string[] fileUrl;
        string[] fileName = new string[] { };
        string[] fileExt = new string[] { };
        List<Attachment> attachmentsList = new List<Attachment>();

        public FacebookService(converzaContext dbcontext, ITenantService tenantService)
        {
            _dbcontext = dbcontext;
            _tenantService = tenantService;
            dbOperations = new DbOperations(dbcontext);
            CommonFunctions.LoadAppSettings();
        }
        
        // Called by FacebookController and its purpose is to recieve data from Facebook webhook
        public async Task<bool> ReceiveMessageFromFacebook(string request)
        {
            WriteRequestLog("Facebook ReceiveMessageFromFacebook Request", request);

            bool success = false;

            try
            {
                FacebookWebhookVM webhookModel = JsonConvert.DeserializeObject<FacebookWebhookVM>(request);
                
                string connectionId = "";
                
                List<Attachment> attachmentsList = new List<Attachment>();
               
                //attachments
                foreach (var entry in webhookModel.entry)
                {
                    // Resolve tenant from FbPage (bypass global query filter)
                    FbPage fbPage = _dbcontext.FbPages.IgnoreQueryFilters().Where(x => x.PageId == entry.id && x.IsActive == true).FirstOrDefault();
                    if (fbPage == null)
                    {
                        return success;
                    }
                    else
                    {
                        _tenantService.SetTenantId(fbPage.Organizationid);
                        pageToken = fbPage.PageToken;
                        pageId = fbPage.PageId;
                        pageName = fbPage.PageName;
                        channelId =  dbOperations.GetChannelbyPageId(fbPage.PageId).Id;
                    }
                       
                    foreach (var messaging in entry.messaging)
                    {
                        message = messaging.message.text;
                        connectionId = messaging.sender.id;                        
                        if (messaging.message.attachments != null)
                        {                           
                            attachmentsList = await AddAttachmentsToList(messaging.message.attachments);                           
                        }
                    }
                }

                if (!string.IsNullOrEmpty(connectionId))
                {
                    Conversation conversation = new Conversation();
                    
                    Customer customer = dbOperations.GetCustomerByConnection(connectionId);
                    
                    if (customer != null) // Customer will be null when first message is recieved from facebook
                    {
                        conversation = dbOperations.GetConversationByCustomerId(customer.Id);
                    }

                    if (attachmentsList.Count > 0) // If attachment is recieved process it otherwise process text message
                    {
                        await Task.Delay(500);
                        success = await SendAttachmentsToChatHub(conversation, attachmentsList, customer.Id, connectionId, channelId);
                    }
                    else 
                    {
                        await SendTextMessageToChatHub(conversation, customer?.Id, connectionId, channelId);                    
                    }
                }
            }
            catch (Exception ex) 
            {
                WriteErrorLog("Facebook ReceiveMessageFromFacebook Exception", ex);
                success = false;
            }

            return success;

        }

        // Collect user details from Facebook
        private async Task<string> GetClientInfoFromFacebook(string senderId, string pageToken)
        {
            string customerName = "";            
            
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(string.Format(FacebookURLs.GetClientInfo, FacebookApiVersion, senderId, pageToken));
                    string json = await response.Content.ReadAsStringAsync();

                    WriteRequestLog("Facebook GetClientInfoFromFacebook Request", json);

                    FbCustomerInfo fbCustomerInfo = JsonConvert.DeserializeObject<FbCustomerInfo>(json);
                    customerName = fbCustomerInfo.Name;
                }
            }
            catch(Exception exception)
            {
                WriteErrorLog("Facebook GetClientInfoFromFacebook Exception", exception);
            }

            return customerName;
        }        

        // Add to local list of attachments recieved from Facebook
        private async Task<List<Attachment>> AddAttachmentsToList(IList<Attachment> attachmentModel)
        {
            List<Attachment> attachmentsList = new List<Attachment>();

            try
            {
                foreach (var attachment in attachmentModel)
                {
                    Attachment attachmentObject = new Attachment();
                    attachmentObject.payload = new Payload();
                    attachmentObject.type = attachment.type;
                    attachmentObject.payload.url = attachment.payload.url;

                    attachmentsList.Add(attachmentObject);
                }
            }
            catch(Exception exception)
            {
                WriteErrorLog("Facebook AddAttachmentsToList Exception", exception);
            }

            return attachmentsList;
        }

        // Sent attachments received from facebook to chathub
        private async Task<bool> SendAttachmentsToChatHub(Conversation conversation, IList<Attachment> attachmentsList, long customerId, string connectionId, string channelId)
        {
            bool success = false;

            try
            {
                foreach (var attachment in attachmentsList)
                {
                    fileUrl = attachment.payload.url.Split("/");
                    fileName = fileUrl[5].Split(".");
                    fileExt = fileName[1].Split("?");
                    string fileNewName = conversation.Conversationuid + "_" + Guid.NewGuid() + "." + fileExt[0];

                    using (var httpClient = new HttpClient())
                    {
                        // Download the file from the URL facebook url
                        var fileBytes = await httpClient.GetByteArrayAsync(attachment.payload.url);

                        await AmazonS3Helper.UploadMediaToS3Async(fileBytes,  fileNewName);

                        privateChat.DocumentOrignalname = fileNewName;
                        privateChat.DocumentName = fileNewName;

                        customerChatVM.DocumentOrignalname = fileNewName;
                        customerChatVM.DocumentName = fileNewName;

                        if (fileExt[0].ToLower() == "png" || fileExt[0].ToLower() == "jpg" || fileExt[0].ToLower() == "jpeg")
                        {
                            privateChat.DocumentType = "image/";
                            privateChat.DocumentType += fileExt[0];
                            privateChat.Icon = string.Empty;

                            customerChatVM.DocumentType = "image/";
                            customerChatVM.DocumentType += fileExt[0];
                            customerChatVM.Icon = string.Empty;
                        }
                        else
                        {
                            privateChat.DocumentType = fileExt[0];
                            privateChat.Icon = "file-text-outline"; // CODE TODO: Move Hardcode strings to constants
                            customerChatVM.DocumentType = fileExt[0];
                            customerChatVM.Icon = "file-text-outline";
                        }
                    }
                    if (customerId > 0 && conversation != null)
                    {
                        PopulatePrivateChat(conversation, customerId);
                    }
                    else
                    {
                        GenerateConversationUId();
                    }

                    await SendMessageToChatHubAgent(connectionId, channelId);
                }

                success = true;
            }
            catch (Exception exception) 
            {
                WriteErrorLog("Facebook SendAttachmentsToChatHub Exception", exception);
                success = false;
            }

            return success;
          
        }

        // Sent text message received from facebook to chathub
        private async Task<bool> SendTextMessageToChatHub(Conversation conversation, long? customerId, string? connectionId, string channelId)
        {
            bool success = false;

            try
            {
                if (customerId > 0 && conversation != null && attachmentsList.Count < 1)
                {
                    PopulatePrivateChat(conversation, customerId??0);
                }
                else
                {
                    GenerateConversationUId();
                }

                await SendMessageToChatHubAgent(connectionId, channelId);
                
                success = true;
            }
            catch (Exception exception)
            {
                WriteErrorLog("Facebook SendTextMessageToChatHub Exception", exception);
                success = false;
            }

            return success;
        }

        void PopulatePrivateChat(Conversation conversation, long customerId)
        {
            try
            {
                privateChat.Message = string.IsNullOrEmpty(message) ? "Multimedia" : message;
                privateChat.ConversationUid = conversation.Conversationuid;
                privateChat.IsFromWidget = true; // This flag identies that conversation is from agent or admin side
                privateChat.CustomerId = customerId;
                privateChat.AgentId = conversation.Agentid;
                privateChat.GroupId = conversation.Groupid;
                privateChat.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";

                customerChatVM.ConversationUId = conversation.Conversationuid;
                customerChatVM.CustomerId = customerId;
            }
            catch(Exception exception)
            {
                WriteErrorLog("Facebook PopulatePrivateChat Exception", exception);
            }
        }

        async Task SendMessageToChatHubAgent(string connectionId, string channelId)
        {
            try
            {
                customerChatVM.Name = await GetClientInfoFromFacebook(connectionId, pageToken);
                customerChatVM.Message = string.IsNullOrEmpty(message) ? "Multimedia" : message;
                customerChatVM.Source = Facebook;
                customerChatVM.Channelid = channelId;
                customerChatVM.ConnectionId = connectionId;
                customerChatVM.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";
                customerChatVM.IsFromWidget = true;
                customerChatVM.PageId = pageId;
                customerChatVM.PageName = pageName;
                customerChatVM.Timezone = "test"; // TODO: This property is not nullable and we are not getting timezone from facebook. Have to figure is out.
                customerChatVM.CallerAppType = (int)CallerAppType.Facebook;
                customerChatVM.OrganizationId = _tenantService.GetTenantId();
                customerChatVM.TempChatId = Guid.NewGuid().ToString();

                string token = await ChatHubAccessTokenHelper.GetChatHubAccessToken(channelId);
                HubService.HubService objHubService = new HubService.HubService(token);
                await objHubService.SendMesageToAgent(customerChatVM, privateChat);
            }
            catch(Exception exception)
            {
                WriteErrorLog("Facebook SendMessageToChatHubAgent Exception", exception);
            }
        }

        void GenerateConversationUId()
        {
            customerChatVM.ConversationUId = Guid.NewGuid().ToString();
            customerChatVM.TempChatId = Guid.NewGuid().ToString();
            customerChatVM.CustomerId = -1;
        }

    }  
}
