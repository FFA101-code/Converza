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
using System.Net.Http.Headers;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;
using ViewModels.Customers;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private converzaContext _dbcontext;
        private readonly ITenantService _tenantService;
        private DbOperations dbOperations;
        //private string WhatsAppToken = string.Empty;
        private string customerName = string.Empty;
        private string message = string.Empty;
        CustomerChatVM customerChatVM = new CustomerChatVM();
        PrivateChat privateChat = new PrivateChat();

        public WhatsAppService(converzaContext dbcontext, ITenantService tenantService)
        {
            _dbcontext = dbcontext;
            _tenantService = tenantService;
            dbOperations = new DbOperations(dbcontext);
            LoadAppSettings();
        }

        // Called by WhatsApp Controller and its purpose is to recieve data from WhatsApp webhook and sent to agent via SignalR
        public async Task<bool> ReceiveMessageFromWhatsApp(string requestBody)
        {
            WriteRequestLog("WhatsApp ReceiveMessageFromWhatsApp Request", requestBody);

            byte [] fileBytes;

            try
            {
                WhatsAppBusinessAccount whatsAppBusinessAccount = JsonConvert.DeserializeObject<WhatsAppBusinessAccount>(requestBody);
                if (whatsAppBusinessAccount.Entry[0].Changes[0].Value.Messages == null) // Return true if invalid data is received from WhatsApp
                {
                    return true;
                }
                else
                {
                    // Resolve tenant from WhatsApp phone number (bypass global query filter)
                    string phoneNumberId = whatsAppBusinessAccount.Entry[0].Changes[0].Value.Metadata?.PhoneNumberId;
                    if (!string.IsNullOrEmpty(phoneNumberId))
                    {
                        var whatsappNumber = _dbcontext.WhatsappNumbers.IgnoreQueryFilters().Where(x => x.PhoneId == phoneNumberId).FirstOrDefault();
                        if (whatsappNumber != null)
                        {
                            _tenantService.SetTenantId(whatsappNumber.Organizationid);
                        }
                    }
                    Conversation conversation = new Conversation();
                    Customer customer = new Customer();

                    // This is supposed to be cell number of the sender customer
                    string connectionId = whatsAppBusinessAccount.Entry[0].Changes[0].Value.Messages[0].From;

                    // WhatsApp profile name
                    customerName = whatsAppBusinessAccount.Entry[0].Changes[0].Value.Contacts[0].Profile.Name;

                    // The actual message 
                    message = whatsAppBusinessAccount.Entry[0].Changes[0].Value.Messages[0].Text?.Body;
                    conversation.Content = message;

                    if (!string.IsNullOrEmpty(connectionId)) // This is to make it fail safe for something went wrong
                    {
                        customer = dbOperations.GetCustomerByConnection(connectionId); // Get customer againt connection id

                        if (customer != null) // For existing customer
                        {
                            conversation = dbOperations.GetConversationByCustomerId(customer.Id); // Get conversation against customer id
                            conversation.Content = message;
                        }
                    }
                    
                    var fileDetails = GetFileDetails(whatsAppBusinessAccount.Entry[0].Changes[0].Value.Messages); // Get file information

                    if (fileDetails!=null && string.IsNullOrEmpty(message)) // For media including with caption
                    {
                        fileBytes = await GetMediaBytes(fileDetails.Id); // Bytes of media recieved
                        await SendAttachmentsToChatHub(conversation, fileDetails.Caption, fileBytes, customer?.Id, connectionId); // Upload media to AWS & Send to signalR for agent delivery
                        return true;
                    }
                    else // For message only
                    {
                        await SendTextMessagetoChatHub(conversation, customer?.Id, connectionId);
                        return true;
                    }
                }
            }
            catch (Exception exception) 
            {
                WriteErrorLog("WhatsAppService ReceiveMessageFromWhatsApp Exception", exception);
                return false ;
            }

        }

        // Sent text message received from WhatsApp to chathub
        private async Task<bool> SendTextMessagetoChatHub(Conversation conversation, long? customerId, string? connectionId)
        {
            bool success = false;
            try
            {
                if (customerId > 0 && conversation != null)
                {
                    privateChat.Message = conversation.Content;
                    privateChat.ConversationUid = conversation.Conversationuid;
                    privateChat.IsFromWidget = true;
                    privateChat.CustomerId = customerId;
                    privateChat.AgentId = conversation.Agentid;
                    privateChat.GroupId = conversation.Groupid;
                    privateChat.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";
                    customerChatVM.ConversationUId = conversation.Conversationuid;
                    customerChatVM.CustomerId = customerId;
                }
                else
                {
                    customerChatVM.ConversationUId = Guid.NewGuid().ToString();
                    customerChatVM.CustomerId = -1;
                }

                customerChatVM.Name = customerName;
                customerChatVM.Message = conversation.Content;
                customerChatVM.Source = CommonFunctions.Whatsapp;// "Facebook";
                customerChatVM.Channelid = "8fb4a6e3-47c3-4553-a960-ee6f7d29e741"; //
                customerChatVM.ConnectionId = connectionId;
                customerChatVM.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";
                customerChatVM.IsFromWidget = true;
                customerChatVM.PageId = null;
                customerChatVM.PageName = null;
                customerChatVM.Timezone = "test";
                customerChatVM.CallerAppType = (int)CallerAppType.WhatsApp;
                customerChatVM.OrganizationId = _tenantService.GetTenantId();
                customerChatVM.TempChatId = Guid.NewGuid().ToString();
                string token = await ChatHubAccessTokenHelper.GetChatHubAccessToken("8fb4a6e3-47c3-4553-a960-ee6f7d29e741");
                HubService.HubService objHubService = new HubService.HubService(token);
                await objHubService.SendMesageToAgent(customerChatVM, privateChat);

                success = true;
            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp SendTextMessagetoChatHub Exception", exception);
                success = false;
            }
            return success;
        }

        // Sent attachments received from WhatsApp to chathub
        private async Task<bool> SendAttachmentsToChatHub(Conversation conversation,string imgCaption, byte[]fileBytes, long?customerId, string connectionId)
        {
            bool success = false;
            try
            {
                string fileExtension = GetFileExtension(Convert.ToBase64String(fileBytes));
                string fileName = conversation.Conversationuid + "_" + Guid.NewGuid() + "." + fileExtension;
                await AmazonS3Helper.UploadMediaToS3Async(fileBytes, fileName);

                privateChat.DocumentOrignalname = fileName;
                privateChat.DocumentName = fileName;

                customerChatVM.DocumentOrignalname = fileName;
                customerChatVM.DocumentName = fileName;

                if (fileExtension.ToLower() == "png" || fileExtension.ToLower() == "jpg" || fileExtension.ToLower() == "jpeg")
                {
                    privateChat.DocumentType = "image/";
                    privateChat.DocumentType += fileExtension;
                    privateChat.Icon = string.Empty;
                    customerChatVM.DocumentType = "image/";
                    customerChatVM.DocumentType += fileExtension;
                    customerChatVM.Icon = string.Empty;
                }
                else
                {
                    privateChat.DocumentType = fileExtension;
                    privateChat.Icon = "file-text-outline";
                    customerChatVM.DocumentType = fileExtension;
                    customerChatVM.Icon = "file-text-outline";
                }

                if (customerId > 0 && conversation != null)
                {
                    privateChat.Message = string.IsNullOrEmpty(imgCaption) ? "Multimedia" : imgCaption;
                    privateChat.ConversationUid = conversation.Conversationuid;
                    privateChat.IsFromWidget = true;
                    privateChat.CustomerId = customerId;
                    privateChat.AgentId = conversation.Agentid;
                    privateChat.GroupId = conversation.Groupid;
                    privateChat.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";
                    customerChatVM.ConversationUId = conversation.Conversationuid;
                    customerChatVM.CustomerId = customerId;
                }
                else
                {
                    customerChatVM.ConversationUId = Guid.NewGuid().ToString();
                    customerChatVM.CustomerId = -1;
                }

                customerChatVM.Name = customerName;
                customerChatVM.Message = string.IsNullOrEmpty(imgCaption) ? "Multimedia" : imgCaption;
                customerChatVM.Source = CommonFunctions.Whatsapp;// "Whatsapp";
                customerChatVM.Channelid = "8fb4a6e3-47c3-4553-a960-ee6f7d29e741";
                customerChatVM.ConnectionId = connectionId;
                customerChatVM.Type = !string.IsNullOrEmpty(privateChat.DocumentOrignalname) ? "file" : "text";
                customerChatVM.IsFromWidget = true;
                customerChatVM.PageId = string.Empty;
                customerChatVM.PageName = string.Empty;
                customerChatVM.Timezone = "test";
                customerChatVM.CallerAppType = (int)CallerAppType.WhatsApp;
                customerChatVM.OrganizationId = _tenantService.GetTenantId();
                customerChatVM.TempChatId = Guid.NewGuid().ToString();
                string token = await ChatHubAccessTokenHelper.GetChatHubAccessToken("8fb4a6e3-47c3-4553-a960-ee6f7d29e741");
                HubService.HubService objHubService = new HubService.HubService(token);

                await objHubService.SendMesageToAgent(customerChatVM, privateChat);
                success = true;
            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp SendAttachmentsToChatHub Exception", exception);
                success = false;
            }
           return success;
        }

        private async Task<byte[]> GetMediaBytes(string mediaId) 
        {
            byte[] imageBytes;
            try
            {
                var client = new HttpClient();
                client.BaseAddress = new Uri(WhatsAppURLs.BaseURL);

                var request = new HttpRequestMessage(HttpMethod.Get, "v" + CommonFunctions.FacebookApiVersion + "/" + mediaId);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", CommonFunctions.WhatsAppToken);
                var response = await client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                RetiveMediaUrl retiveMediaUrl = JsonConvert.DeserializeObject<RetiveMediaUrl>(content);
                //url = retiveMediaUrl.url;
                imageBytes = await GetFileBytes(retiveMediaUrl.url);

                return imageBytes;
            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp GetMediaBytes Exception", exception);
                return null;
            }
        }

        private async Task<byte[]> GetFileBytes(string MediaUrl) 
        {
            byte[] imageBytes;

            try
            {
                using (var client = new HttpClient())
                {
                   
                    var request = new HttpRequestMessage(HttpMethod.Get, MediaUrl);
                    request.Headers.Add("Authorization", "Bearer " + CommonFunctions.WhatsAppToken);
                    request.Headers.Add("User-Agent", "PostmanRuntime/7.28.4");
                    request.Headers.Add("Host", "lookaside.fbsbx.com");
                    var response = await client.SendAsync(request);
                    imageBytes = await response.Content.ReadAsByteArrayAsync();
                }

            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp GetFileB Exception", exception);
                return null;
            }

            return imageBytes;
        }

        public static string GetFileExtension(string base64String)
        {
            var data = base64String.Substring(0, 5);
            // return "pdf";
            switch (data.ToUpper())
            {
                case "IVBOR":
                    return "png";
                case "/9J/4":
                    return "jpg";
                case "AAAAG":
                    return "mp4";
                case "T2DNU":
                    return "mp3";
                case "JVBER":
                    return "pdf";
                case "U1PKC":
                    return "txt";
                case "AAABA":
                    return "ico";
                case "UMFYI":
                    return "rar";
                case "E1XYD":
                    return "rtf";
                case "MQOWM":
                case "77U/M":
                    return "srt";
                case "PCFET":
                    return "jpeg";
                default:
                    return string.Empty;
            }
        }

        private FileDetails GetFileDetails(List<ViewModels.ChatHubViewModels.Messages> Messages)
        {
            FileDetails ObjReturn = new FileDetails();

            try
            {
               
                if (Messages[0].Image != null)
                {
                    ObjReturn.Id = Messages[0].Image.Id;
                    ObjReturn.Caption = Messages[0].Image.Caption;

                }
                else if (Messages[0].document != null)
                {
                    ObjReturn.Id = Messages[0].document.Id;
                    ObjReturn.Caption = Messages[0].document.Caption;

                }
                else if (Messages[0].audio != null)
                {
                    ObjReturn.Id = Messages[0].audio.Id;
                

                }
                else if (Messages[0].video != null)
                {
                    ObjReturn.Id = Messages[0].video.Id;
                    ObjReturn.Caption = Messages[0].video.Caption;

                }

                return ObjReturn;
            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp GetFileDetails Exception", exception);
                return ObjReturn;
            }
        }

        public Task List()
        {
            throw new NotImplementedException();
        }
    }

        public class RetiveMediaUrl
        {
            public string url { get; set; }
            public string mime_type { get; set; }
            public string sha256 { get; set; }
            public int file_size { get; set; }
            public string id { get; set; }
            public string messaging_product { get; set; }
        }

}
