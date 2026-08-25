using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace ChatModule.SignalRHandlers
{
    public class UpdateConversationDetailsHandler
    {
        private converzaContext _context;
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public UpdateConversationDetailsHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
            _context = context;
        }

        public async Task UpdateConversationDetails(string conversationId, int triggerEvent)
        {
            try
            {
                Conversationdetail conversation = _dbOperations.GetConversationDetail(conversationId);
                conversation.Tiggerevent = triggerEvent;
                _context.SaveChanges(); 
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.UpdateConversationDetails, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.UpdateConversationDetails + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
