using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;
using static DataAccessLayer.CommonFunctions.CommonFunctions;

namespace ChatModule.SignalRHandlers
{
    public class AssignChatHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public AssignChatHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context); 
        }

        public async Task AssignChat(List<long> groupIds, long conversationId, string groupName, long agentId)
        {
            try
            {
                WriteRequestLog(RequestLogMessages.AssignChat, RequestLogMessages.AssignChat); // Request Logging

                bool alreadyAssigned = await IsConversationAlreadyAssigned(groupIds[0], conversationId, groupName, agentId);

                WriteRequestLog(RequestLogMessages.VerifyConversation, alreadyAssigned.ToString()); // Request Logging

                if (alreadyAssigned)
                    return;

                await _chatHub.AssingnedChatListener(groupIds[0], conversationId, groupName, agentId);
                _chatHub.NotificationListener(groupName, conversationId, agentId);
            }
            catch (Exception exception)
            {
                WriteErrorLog(ServerSideListeners.AssignChat, exception);
                _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.AssignChat + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

        private async Task<bool> IsConversationAlreadyAssigned(long groupId, long conversationId, string groupName, long agentId)
        {

            bool alreadyAssigned = false;

            try
            {
                Conversation conversation = _dbOperations.GetConversation(conversationId);

                ConversationVM conversationVM = new ConversationVM()
                {
                    Content = "",
                    FromUserId = conversation.Customerid,
                    Sender = ConversationTypes.System,
                    Timestamp = Convert.ToDateTime(DateTime.Now.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss")),//,DateTime.Now,
                    IsFromWidget = false,
                    Type = ConversationTypes.System
                };

                if (conversation != null)
                {
                    if (conversation.Groupid == groupId && (agentId > 0 && conversation.Agentid == agentId))
                    {
                        string agentName = _dbOperations.GetUserMasterByUserId(agentId).Firstname;
                        conversationVM.Content = string.Format(Messages.ConversationAlreadyAssignedToAgent, agentName);
                        _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, conversationVM);
                        alreadyAssigned = true;
                    }
                    else if (agentId == 0 && conversation.Groupid == groupId)
                    {
                        conversationVM.Content = string.Format(Messages.ConversationAlreadyAssignedToGroup, groupName);
                        _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, conversationVM);
                        alreadyAssigned = true;
                    }
                }
            }
            catch (Exception exception)
            {
                WriteErrorLog(ServerSideListeners.IsConversationAlreadyAssigned, exception);
                _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.IsConversationAlreadyAssigned + "\n" + exception.Message + "\n" + exception.StackTrace);
            }

            return alreadyAssigned;
        }

    }
}
