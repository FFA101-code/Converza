using ChatModule.Constants;
using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Hubs;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewModels.Common;
using ViewModels.Customers;
using ChatModule.Helpers;
using static DataAccessLayer.CommonFunctions.CommonFunctions;
using DataAccessLayer.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class SendPrivateMessageHandler
    {
        private DbOperations dbOperations;
        private readonly converzaContext _context;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public SendPrivateMessageHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _context = context;
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            dbOperations = new DbOperations(context);
        }

        public async Task<ConversationVM> SendPrivateMessage(PrivateChat privateChat)
        {
            try
            {
                WriteRequestLog(RequestLogMessages.SendPrivateMessage, JsonConvert.SerializeObject(privateChat)); // Request Logging

                Usermaster agent = dbOperations.GetUserMasterByUserId(privateChat.AgentId);
                Customer customer = dbOperations.GetCustomer(privateChat.CustomerId);

                if (!string.IsNullOrEmpty(privateChat.Message.Trim()))
                {
                    if (privateChat.IsFromWidget)
                    {
                        return await CustomerSentMessage(privateChat, agent, customer);
                    }
                    else
                    {
                        return await AgentSentMessage(privateChat, agent, customer);
                    }
                }
            }
            catch (Exception exception)
            {
                WriteErrorLog(ServerSideListeners.SendPrivateMessage, exception);
                _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.SendPrivateMessage + "\n" + exception.Message + "\n" + exception.StackTrace);
            }

            return new ConversationVM();
        }

        public async Task<ConversationVM> CustomerSentMessage(PrivateChat privateChat, Usermaster agent, Customer customer)
        {
            Conversation conversation = dbOperations.GetConversation(privateChat.ConversationUid);
            int orgId = agent?.Organizationid ?? conversation?.Organizationid ?? 0;

            if (agent?.DeviceToken != null)
            {
                SendFcmNotificationIsFromWidget(privateChat, agent, customer, conversation);
            }

            ConversationVM messageViewModels = PopulateConversationVMCustomer(privateChat, customer, conversation);
            await AddFilesToConversationViewModel(privateChat, messageViewModels);

            // Initialize connectionIds list with agent connection
            List<string> connectionIds = new List<string>();

            if (agent != null)
            {
                if (!String.IsNullOrEmpty(agent.Userconnectionid))
                    connectionIds.Add(agent.Userconnectionid);

                if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                    connectionIds.Add(agent.Mobileuserconnectionid);

                // Add super admin connections
                foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                {
                    if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                        connectionIds.Add(superAdminConnection.AdminConnectionId);

                    if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                        connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                }

                long groupId = 0;

                // First attempt to get group id
                if (privateChat.GroupId != null && privateChat.GroupId > 0)
                {
                    // Get group name
                    groupId = (long) privateChat.GroupId;
                }

                // Second attempt to get group id
                if (conversation != null && conversation.Groupid != null && conversation.Groupid > 0)
                {
                    // Get group id from conversation object
                    groupId = (long) conversation.Groupid;
                }

                // Add group admin connections
                List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains(groupId)).ToList();
                foreach (var groupAdminConnection in groupAdminConnectionFiltered)
                {
                    if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                        connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                    if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                        connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
                }
                
                await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Receive, messageViewModels);
            }
            else if (conversation.Groupid > 0)
            {
                string groupName = dbOperations.GetUserGroup(conversation.Groupid).Groupname;
                await _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.Receive, messageViewModels); // Message not being delivered at the group level :(
                WriteRequestLog("ReceiveMessage sent", string.Format(RequestLogMessages.ReceiveMessageSentToGroup, groupName));
            }
            else
            {
                // Send message to super admins and group admins

                foreach (var superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                {
                    if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                        connectionIds.Add(superAdminConnection.AdminConnectionId);

                    if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                        connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                }

                await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Receive, messageViewModels);
            }

            // Code to call receive listener against connectionid and mobileconnectionid goes here after checking if they are empty or not.
            List<string> customerconnectionIds = new List<string>();

            if (!string.IsNullOrEmpty(customer.Connectionid))
                customerconnectionIds.Add(customer.Connectionid);

            if (!string.IsNullOrEmpty(customer.Mobileconnectionid))
                customerconnectionIds.Add(customer.Mobileconnectionid);

            if(customerconnectionIds.Count > 0)
            {
                await _chatHub.Clients.Clients(customerconnectionIds).SendAsync(ClientSideListeners.Receive, messageViewModels);
                WriteRequestLog(ClientSideListeners.Receive, JsonConvert.SerializeObject(messageViewModels));
            }

            return messageViewModels;
        }

        public async Task<ConversationVM> AgentSentMessage(PrivateChat privateChat, Usermaster agent, Customer customer)
        {
            // Conversationuid is the same which is created from client. It is populated when admin clicks on particular chat
            Conversation conversation = dbOperations.GetConversation(privateChat.ConversationUid);
            int orgId = agent?.Organizationid ?? conversation?.Organizationid ?? 0;

            CommonFunctions.ConversationStatus conversationStatus = (CommonFunctions.ConversationStatus)conversation.Status;
            bool isAgentReplied = conversation.Isagentreplied;

            string originalMessage = privateChat.Message;
            string originalMessageType = privateChat.Type;
            string originalMessageConversationType = privateChat.ConversationType;
            string originalTempChatId = privateChat.TempChatId;

            // Update conversation against agent
            _commonHandler.UpdateConversation(privateChat.ConversationUid, privateChat.Message, privateChat.AgentId ?? 0, privateChat.GroupId ?? 0, privateChat.ConversationType, privateChat.Caption);

            if (conversationStatus != CommonFunctions.ConversationStatus.Assigned && conversationStatus != CommonFunctions.ConversationStatus.Resolved && isAgentReplied == false) // Condition should be if conversation is not assigned and not resolved then 
            {
                await _commonHandler.SaveConversationDetails(0, privateChat.AgentId ?? 0, privateChat.ConversationUid, string.Format(Messages.ChatHasBeenEngaged,
                                    agent.Username), privateChat.IsFromWidget, Convert.ToInt32(Tiggerevent.AssignedToAgent),
                                    0, privateChat.DocumentOrignalname, privateChat.DocumentName, privateChat.DocumentType, privateChat.Icon, privateChat.Timezone, privateChat.Caption, Guid.NewGuid().ToString(), ConversationTypes.System, false);

                privateChat.Message = string.Format(Messages.ChatHasBeenEngaged,
                                        agent.Username);
                privateChat.Type = "system";
                privateChat.ConversationType = ConversationTypes.System;
                privateChat.TempChatId = Guid.NewGuid().ToString();

                ConversationVM messageViewModel1 = PopulateConversationVMAgent(privateChat, agent, customer, conversation);
                await AddFilesToConversationViewModel(privateChat, messageViewModel1);

                string groupName = string.Empty;
                if (conversation != null && conversation.Groupid != null && conversation.Groupid > 0)
                {
                    // Get group id from conversation object
                    groupName = dbOperations.GetUserGroup(conversation.Groupid).Groupname;
                }

                if(groupName != null)
                {
                    await _chatHub.Clients.Group($"{orgId}_{groupName}").SendAsync(ClientSideListeners.Receive, messageViewModel1);
                }
                else
                {
                    // Initialize connections list with agent connections
                    List<string> connectionIds = new List<string>();

                    // Add super admin connections
                    foreach (SuperAdminConnection superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
                    {
                        if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                            connectionIds.Add(superAdminConnection.AdminConnectionId);

                        if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                            connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
                    }

                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Receive, messageViewModel1);
                    WriteRequestLog(RequestLogMessages.ListenersReceive, JsonConvert.SerializeObject(messageViewModel1));
                }

                privateChat.Message = originalMessage;
                privateChat.Type = originalMessageType;
                privateChat.ConversationType = originalMessageConversationType;
                privateChat.TempChatId = originalTempChatId;
            }

            // Save convesations details as it is and always executed
            await _commonHandler.SaveConversationDetails((long)privateChat.CustomerId, privateChat.AgentId ?? 0, privateChat.ConversationUid,
                                privateChat.Message, privateChat.IsFromWidget, Convert.ToInt32(Tiggerevent.Conversation),
                                conversation.Groupid ?? 0, privateChat.DocumentOrignalname, privateChat.DocumentName, privateChat.DocumentType,
                                privateChat.Icon, privateChat.Timezone, privateChat.Caption, privateChat.TempChatId, privateChat.Type, true);

            ConversationVM messageViewModel = PopulateConversationVMAgent(privateChat, agent, customer, conversation);
            await AddFilesToConversationViewModel(privateChat, messageViewModel);
            await CallReceiveListener(privateChat, conversation, messageViewModel);

            if (conversation.Source == Facebook)
                PostMessageToFacebook(privateChat.Message, customer.Connectionid, messageViewModel);
            else if (conversation.Source == Whatsapp)
                ReplyBackToWhatsApp(privateChat.Message, customer.Connectionid, messageViewModel, privateChat.DocumentOrignalname);
            else
            {
                // Send receive to mobile as well as web connection ids
                if(!String.IsNullOrEmpty(customer.Connectionid))
                    _chatHub.Clients.Client(customer.Connectionid).SendAsync(ClientSideListeners.Receive, messageViewModel);

                if(!String.IsNullOrEmpty(customer.Mobileconnectionid))
                    _chatHub.Clients.Client(customer.Mobileconnectionid).SendAsync(ClientSideListeners.Receive, messageViewModel);
            }

            // Send Fcm Notifications
            SendFcmNotifications(privateChat, agent, customer, conversation);

            return messageViewModel;
        }

        public ConversationVM PopulateConversationVMCustomer(PrivateChat privateChat, Customer customer, Conversation conversation)
        {
            ConversationVM messageViewModels = new ConversationVM();

            messageViewModels.Content = Regex.Replace(privateChat.Message, @"(?i)<(?!img|a|/a|/img).*?>", string.Empty);
            messageViewModels.FromUserId = (long)privateChat.CustomerId;
            messageViewModels.ToUserId = (long)privateChat.CustomerId; // changed after working on android app
            messageViewModels.Sender = customer?.Fullname;
            messageViewModels.CustomerId = (long)privateChat.CustomerId;
            messageViewModels.CustomerName = customer?.Fullname;
            messageViewModels.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")); // DateTime.Now,
            messageViewModels.IsFromWidget = privateChat.IsFromWidget;
            messageViewModels.Type = privateChat.Type;
            messageViewModels.GroupId = privateChat.GroupId;
            messageViewModels.PageId = privateChat.PageId;
            messageViewModels.PageName = privateChat.PageName;
            messageViewModels.ConversationUid = privateChat.ConversationUid;
            messageViewModels.TempChatId = string.IsNullOrEmpty(privateChat.TempChatId) ? "" : privateChat.TempChatId;
            messageViewModels.Id = privateChat.ConversationDetailId;
            messageViewModels.IsSeen = conversation.IsSeen;
            messageViewModels.Caption = privateChat.Caption;

            return messageViewModels;
        }

        public async Task AddFilesToConversationViewModel(PrivateChat privateChat, ConversationVM messageViewModels)
        {
            messageViewModels.files = new List<Files>();

            messageViewModels.files.Add(new Files
            {
                DocumentName = privateChat.DocumentName,
                Type = privateChat.DocumentType,
                URL = privateChat.Type == "file" ? await GetPreSignedUrl(privateChat.DocumentName, AwsS3AccessKey, AwsS3SecretKey, AwsS3BucketName) : string.Empty,
                Icon = privateChat.Icon
            });
        }

        public ConversationVM PopulateConversationVMAgent(PrivateChat privateChat, Usermaster agent, Customer customer, Conversation conversation)
        {
            // To send to receive listner
            ConversationVM messageViewModel = new ConversationVM();

            messageViewModel.Content = Regex.Replace(privateChat.Message, @"(?i)<(?!img|a|/a|/img).*?>", string.Empty);
            messageViewModel.FromUserId = agent?.Userid;
            messageViewModel.ToUserId = agent?.Userid; // changed after working on android app
            messageViewModel.Sender = agent?.Firstname;
            messageViewModel.CustomerId = (long)privateChat.CustomerId;
            messageViewModel.CustomerName = customer?.Fullname;
            messageViewModel.Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")); //DateTime.Now,
            messageViewModel.IsFromWidget = privateChat.IsFromWidget;
            messageViewModel.AgentId = agent?.Userid;
            messageViewModel.Type = privateChat.Type;
            messageViewModel.GroupId = privateChat.GroupId;
            messageViewModel.PageId = privateChat.PageId;
            messageViewModel.PageName = privateChat.PageName;
            messageViewModel.ConversationUid = privateChat.ConversationUid;
            messageViewModel.TempChatId = string.IsNullOrEmpty(privateChat.TempChatId) ? "" : privateChat.TempChatId;
            messageViewModel.Id = dbOperations.GetLastConversationDetails(privateChat.ConversationUid).Id;
            messageViewModel.IsSeen = conversation.IsSeen;
            messageViewModel.Caption = privateChat.Caption;
            
            return messageViewModel;
        }

        // Sent message to agent, super admins and group admins
        public async Task CallReceiveListener(PrivateChat privateChat, Conversation conversation, ConversationVM messageViewModel)
        {
            // Initialize connections list with agent connections
            List<string> connectionIds = new List<string>();

            long? userId = (conversation.Agentid == 0 || conversation.Agentid == null) ? privateChat.AgentId : conversation.Agentid;

            Usermaster agent = dbOperations.GetUserMasterByUserId(userId);
            int orgId = agent?.Organizationid ?? conversation?.Organizationid ?? 0;

            if (!String.IsNullOrEmpty(agent.Userconnectionid))
                connectionIds.Add(agent.Userconnectionid);

            if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                connectionIds.Add(agent.Mobileuserconnectionid);
      
            // Add super admin connections
            foreach (SuperAdminConnection superAdminConnection in ChatHub.GetSuperAdminConnections(orgId))
            {
                if (!string.IsNullOrEmpty(superAdminConnection.AdminConnectionId))
                    connectionIds.Add(superAdminConnection.AdminConnectionId);

                if (!string.IsNullOrEmpty(superAdminConnection.AdminMobileConnectionId))
                    connectionIds.Add(superAdminConnection.AdminMobileConnectionId);
            }

            // Add group admin connections
            List<GroupAdminConnection> groupAdminConnectionFiltered = ChatHub.GetGroupAdminConnections(orgId).Where(x => x.GroupIdList.Contains((long)privateChat.GroupId)).ToList();
            foreach (GroupAdminConnection groupAdminConnection in groupAdminConnectionFiltered)
            {
                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminConnectionId))
                    connectionIds.Add(groupAdminConnection.GroupAdminConnectionId);

                if (!string.IsNullOrEmpty(groupAdminConnection.GroupAdminMobileConnectionId))
                    connectionIds.Add(groupAdminConnection.GroupAdminMobileConnectionId);
            }

            await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.Receive, messageViewModel);
            WriteRequestLog(RequestLogMessages.ListenersReceive, JsonConvert.SerializeObject(messageViewModel));
        }

        // Send fcm notifications for mobile
        public async Task SendFcmNotificationIsFromWidget(PrivateChat privateChat, Usermaster agent, Customer customer, Conversation conversation)
        {
            Fcmconfiguration fcmconfiguration = dbOperations.GetFcmConfiguration(privateChat.IsFromWidget);
            int FcmNotificationsCount = dbOperations.UpdateFcmNotificationsCount(privateChat.AgentId ?? 0);
            FcmNotifications.FcmNotifications.SendNotification(customer.Fullname, privateChat.Message, agent?.DeviceToken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);
        }

        public async Task SendFcmNotifications(PrivateChat privateChat, Usermaster agent, Customer customer, Conversation conversation)
        {
            // Following logic is only to send notifications on mobile
            // Checks to ensure that we are not sending notification to the same agent
            if (string.IsNullOrEmpty(customer?.Mobiletoken) && privateChat.AgentId != conversation.Agentid)
            {
                var agents = dbOperations.GetUserMasterByUserId(conversation.Agentid);
                if (agent?.DeviceToken != null)
                {
                    Fcmconfiguration fcmconfiguration = dbOperations.GetFcmConfiguration(privateChat.IsFromWidget);
                    int FcmNotificationsCount = dbOperations.UpdateFcmNotificationsCount(privateChat.CustomerId ?? 0);
                    FcmNotifications.FcmNotifications.SendNotification(customer.Fullname, privateChat.Message, agents?.DeviceToken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);
                    WriteRequestLog(RequestLogMessages.SendFcmNotificationsAgent, "Device Token:" + agent?.DeviceToken + " Agent Id " + privateChat?.AgentId);
                }
            }
            else if (!string.IsNullOrEmpty(customer?.Mobiletoken)) // Used to send notification to customer
            {
                Fcmconfiguration fcmconfiguration = dbOperations.GetFcmConfiguration(privateChat.IsFromWidget);
                int FcmNotificationsCount = dbOperations.UpdateFcmNotificationsCount(privateChat.CustomerId ?? 0);
                FcmNotifications.FcmNotifications.SendNotification(customer.Fullname, privateChat.Message, customer?.Mobiletoken, conversation.Conversationuid, fcmconfiguration.Senderid, fcmconfiguration.Serverkey, FcmNotificationsCount, conversation.Source);
                WriteRequestLog(RequestLogMessages.SendFcmNotificationsCustomer, "Mobile Token:" + customer?.Mobiletoken + " Customer Id: " + privateChat?.CustomerId);
            }
        }

        #region Reply to Facebook client

        public async Task PostMessageToFacebook(string Message, string RecipientId, ConversationVM messageViewModel)
        {
            try
            {
                

                FbPage fbPage = dbOperations.GetFbPageDetails(messageViewModel.PageId);

                if (messageViewModel.files.Count > 0 && !string.IsNullOrEmpty(messageViewModel.files[0].URL))
                {
                    foreach (var file in messageViewModel.files)
                    {
                        await PostAttachmentToFacebook(RecipientId, file.URL, file.Type, messageViewModel.PageId, fbPage.PageToken);
                    }
                }
                else
                {
                    string postParameters = string.Format("access_token={0}&recipient={1}&message={2}", fbPage.PageToken, "{ id:" + RecipientId + "}", "{ text:\"" + Message + "\"}");

                    WriteRequestLog("Facebook PostMessageToFacebook Request", postParameters);
                    WriteRequestLog("Facebook PostMessageToFacebook Request", string.Format(ChatModule.Constants.FacebookURLs.PostMessage, FacebookApiVersion, messageViewModel.PageId));

                    // Response from ApiAI or answer to FB question from user post it to FB back.
                    var client = new HttpClient();
                    var response = await client.PostAsync(string.Format(ChatModule.Constants.FacebookURLs.PostMessage, FacebookApiVersion, messageViewModel.PageId), new StringContent(postParameters, Encoding.UTF8, "application/json"));

                    string resultContent = await response.Content.ReadAsStringAsync();

                    WriteRequestLog("Facebook PostMessageToFacebook Response", resultContent);

                }
            }
            catch(Exception exception)
            {

            }
        }

        public async Task PostAttachmentToFacebook(string recipientId, string url, string fileType, string pageId, string token)
        {
            try
            {

                // Set up the message payload
                var message = new
                {
                    recipient = new
                    {
                        id = recipientId
                    },
                    message = new
                    {
                        attachment = new
                        {
                            type = GetFileType(fileType),
                            payload = new
                            {
                                url = url,
                                is_reusable = false
                            }
                        }
                    }
                };

                // Serialize the message payload to JSON
                var messageJson = JsonConvert.SerializeObject(message);

                // Set up the HTTP client
                var client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Send the request
                var response = client.PostAsync(string.Format(ChatModule.Constants.FacebookURLs.PostMessage, FacebookApiVersion, pageId), new StringContent(messageJson, Encoding.UTF8, "application/json")).Result;

                // Check the result
                if (response.IsSuccessStatusCode) // CODE TODO: Rethink about what to do when image uploading fails
                {
                    Console.WriteLine("Image sent successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to send image. Status code: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private string GetFileType(string fileExtension)
        {
            string Attachmenttype = string.Empty;
            switch (fileExtension)
            {
                case "image/png":
                case "image/jpg":
                case "image/jpeg":
                    Attachmenttype = "image";
                    break;
                case "mp4":
                    Attachmenttype = "video";
                    break;
                case "audio":
                    Attachmenttype = "audio";
                    break;
                case "pdf":
                    Attachmenttype = "file";
                    break;
                default:
                    // Attachment type is invalid. Do something.
                    break;
            }
            return Attachmenttype;
        }
        #endregion

        #region Reply to WhatsApp

        public async Task ReplyBackToWhatsApp(string Message, string RecipientId, ConversationVM messageViewModel, string DocumentOrignalname)
        {
            try
            {
                if (messageViewModel.files.Count > 0 && !string.IsNullOrEmpty(messageViewModel.files[0].URL)) // For sending media to WhatApp
                {
                    foreach (var file in messageViewModel.files)
                    {
                        await SendFileToWhatsApp(RecipientId, file.URL, file.Type, DocumentOrignalname);
                    }
                }
                else // For sending text only
                {
                    // Initialize the HttpClient
                    var client = new HttpClient();

                    var body = $@"{{
                             ""recipient_type"": ""individual"",
                             ""to"": ""{RecipientId}"",
                             ""type"": ""text"",
                             ""messaging_product"": ""whatsapp"",
                             ""text"": {{
                                 ""body"": ""{Message}""
                             }}
                               
                        }}";

                    // Create the HttpRequestMessage
                    var request = new HttpRequestMessage(HttpMethod.Post, WhatsAppURLs.BaseURL + "/v" + FacebookApiVersion + "/" + PhoneNumberId + "/messages"); // 

                    WriteRequestLog("WhatsApp ReplyBackToWhatsApp Request", WhatsAppURLs.BaseURL + "/v" + FacebookApiVersion + "/" + PhoneNumberId + "/messages");

                    request.Headers.Add("Authorization", "Bearer " + WhatsAppToken);
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                    // Send the message
                    var response = await client.SendAsync(request);

                    // Check the status of the request
                    if (response.IsSuccessStatusCode)
                    {
                        WriteRequestLog("WhatsApp ReplyBackToWhatsApp Success", " Status Code: " + response.IsSuccessStatusCode);
                    }
                    else
                    {
                        WriteRequestLog("WhatsApp ReplyBackToWhatsApp Failure", " Status Code: " + response.StatusCode);
                    }
                }
            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp ReplyBackToWhatsApp Exception", exception);
            }
        }

        public async Task SendFileToWhatsApp(string To, string FileUrl, string Type, string DocumentOrignalname)
        {
            try
            {
                DocumentOrignalname.Split(".").First();
                string body = string.Empty;
                // Initialize the HttpClient
                var client = new HttpClient();
                if (Type.Contains("image"))
                {
                    body = $@"{{
                             ""messaging_product"": ""whatsapp"",
                             ""recipient_type"": ""individual"",
                             ""to"": ""{To}"",
                             ""type"": ""image"",
                             ""messaging_product"": ""whatsapp"",
                             ""image"": {{
                                 ""link"": ""{FileUrl}""
                             }}
                        }}";
                }
                else
                {
                    body = $@"{{
                             ""messaging_product"": ""whatsapp"",
                             ""recipient_type"": ""individual"",
                             ""to"": ""{To}"",
                             ""type"": ""document"",
                             ""messaging_product"": ""whatsapp"",
                             ""document"": {{
                                 ""link"": ""{FileUrl}"",
                                 ""filename"": ""{DocumentOrignalname}""
                             }}
                        }}";
                }

                // Create the HttpRequestMessage
                var request = new HttpRequestMessage(HttpMethod.Post, WhatsAppURLs.BaseURL + "/v" + FacebookApiVersion + "/" + PhoneNumberId + "/messages"); // 
                request.Headers.Add("Authorization", "Bearer " + WhatsAppToken);
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                // Send the message
                var response = await client.SendAsync(request);

                // Check the status of the request
                if (response.IsSuccessStatusCode)
                {
                    WriteRequestLog("WhatsApp SendFileToWhatsApp Success", " Status Code: " + response.IsSuccessStatusCode);
                }
                else
                {
                    WriteRequestLog("WhatsApp ReplyBackToWhatsApp Failure", " Status Code: " + response.StatusCode);
                }

            }
            catch (Exception exception)
            {
                WriteErrorLog("WhatsApp SendFileToWhatsApp Exception", exception);
            }
        }

        #endregion

    }
}
