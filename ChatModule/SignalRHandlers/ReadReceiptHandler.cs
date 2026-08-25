using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class ReadReceiptHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public ReadReceiptHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context); 
        }

        public async Task ReadReceipt(ReadReceiptVM model)
        {
            try
            {
                CommonFunctions.WriteRequestLog(RequestLogMessages.ReadReceipt, JsonConvert.SerializeObject(model)); // Request Logging

                Conversation conversation = _dbOperations.GetConversation(model.ConversationUId);

                if (conversation != null)
                {
                    Customer _customer = _dbOperations.GetCustomer(conversation.Customerid);
                    conversation.IsSeen = model.IsSeen;
                    _dbOperations.UpdateConversation(conversation);

                    List<Conversationdetail> conversationdetail = _dbOperations.GetConversationDetailById(model.ConversationDetailId, model.ConversationUId);
                    if (conversationdetail.Count > 0)
                    {
                        var myList = conversationdetail.Select(w => { w.IsSeen = true; return w; }).ToList();
                        _dbOperations.UpdateConversationDetail(myList);
                    }

                    List<string> connectionIds = new List<string>();

                    // Add all agent connection ids
                    var agentList = _dbOperations.GetUserMasterAll();
                    if (agentList.Count > 0)
                    {
                        // Add agent connections
                        foreach (var agent in agentList)
                        {
                            // determine if message is read from client side then add conventional and mobile connection ids bothe
                            if(model.CallerAppType == (int)CallerAppType.Widget || model.CallerAppType == (int)CallerAppType.AndriodCustomer || model.CallerAppType == (int)CallerAppType.IOSCustomer)
                            {
                                if (!String.IsNullOrEmpty(agent.Userconnectionid))
                                    connectionIds.Add(agent.Userconnectionid);

                                if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                    connectionIds.Add(agent.Mobileuserconnectionid);
                            }
                            else
                            {
                                // Message read from admin side logic 
                                if (agent.Userid == model.Id)
                                {
                                    if (model.CallerAppType == (int)CallerAppType.AdminPortal)
                                    {
                                        connectionIds.Add(agent.Mobileuserconnectionid);
                                    }
                                    else if (model.CallerAppType == (int)CallerAppType.AndriodCustomer && model.CallerAppType == (int)CallerAppType.IOSCustomer)
                                    {
                                        connectionIds.Add(agent.Userconnectionid);
                                    }
                                }
                                else
                                {
                                    if (!String.IsNullOrEmpty(agent.Userconnectionid))
                                        connectionIds.Add(agent.Userconnectionid);

                                    if (!String.IsNullOrEmpty(agent.Mobileuserconnectionid))
                                        connectionIds.Add(agent.Mobileuserconnectionid);
                                }
                            }
                        }
                    }

                    // determine if message is read from admin side then add conventional and mobileconnection ids both
                    if(model.CallerAppType == (int)CallerAppType.AdminPortal || model.CallerAppType == (int)CallerAppType.AndroidAdmin || model.CallerAppType == (int)CallerAppType.IOSAdmin)
                    {
                        if(!string.IsNullOrEmpty(_customer.Connectionid))
                            connectionIds.Add(_customer.Connectionid);

                        if (!string.IsNullOrEmpty(_customer.Mobileconnectionid))
                            connectionIds.Add(_customer.Mobileconnectionid);
                    }
                    else
                    {
                        if (model.CallerAppType == (int)CallerAppType.Widget && !string.IsNullOrEmpty(_customer.Mobileconnectionid))
                            connectionIds.Add(_customer.Mobileconnectionid);
                        else if ((model.CallerAppType == (int)CallerAppType.AndriodCustomer || model.CallerAppType == (int)CallerAppType.IOSCustomer) && !string.IsNullOrEmpty(_customer.Connectionid))
                            connectionIds.Add(_customer.Connectionid);
                    }

                    // Usman bhai farmaesh

                    Conversationdetail conversationdetail1 = _dbOperations.GetConversationDetailById(model.ConversationDetailId);
                    

                    ReadReceiptVM objReadReceiptVM = new ReadReceiptVM();
                    objReadReceiptVM.ConversationUId = model.ConversationUId;
                    objReadReceiptVM.ConversationDetailId = model.ConversationDetailId;
                    objReadReceiptVM.IsSeen = model.IsSeen;
                    objReadReceiptVM.TempChatId = conversationdetail1?.TempChatId;
                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.ReadReceiptListener, objReadReceiptVM);

                    // For haseeb trigger unseen listener from here by azhar jokhio
                    UnSeenConversation _unSeenConversation = new UnSeenConversation();
                    _unSeenConversation.unSeenConversationlist = _dbOperations.GetUnSeenConversations();
                    await _chatHub.Clients.Clients(connectionIds).SendAsync(ClientSideListeners.UnSeenConversationCountListener, _unSeenConversation);

                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.ReadReceipt, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.ReadReceipt + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
