using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace ChatModule.SignalRHandlers
{
    public class SyncMessagesHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;
        private readonly converzaContext _context;

        public SyncMessagesHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
            _context = context;
        }

        public async Task SyncMessages(long customerId, long lastconversationdetailsId)
        {
            try
            {
                //Listener for sending pending messages
                if (lastconversationdetailsId > 0 && customerId > 0)
                {
                    QueueConversationVM ObjQueueConversationVM = new QueueConversationVM();
                    ObjQueueConversationVM.ListConversationVM = new List<ConversationVM>();
                    var conversations = _dbOperations.GetQueuedConversationDetailsById(lastconversationdetailsId, customerId);
                    if (conversations.Count > 0)
                    {

                        foreach (var item in conversations)
                        {
                            ConversationVM message = new ConversationVM();
                            message.Id = item.Id;
                            message.Content = item.Content;
                            message.Timestamp = Convert.ToDateTime(item.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")); //item.Timestamp;
                            message.CustomerId = item.Fromuserid;
                            message.ConversationUid = item.Conversationid;
                            message.IsFromWidget = item.Isfromwidget;
                            message.Tiggerevent = item.Tiggerevent;
                            message.Type = item.Type;
                            message.GroupId = item.Groupid;
                            message.IsSeen = item.IsSeen;
                            message.Caption = item.Caption;
                            message.ErrorCode = "";
                            message.files = new List<Files>();
                            message.files.Add(new Files
                            {
                                DocumentName = item.Documentorignalname, //item.Documentname,
                                Type = item.DocumentType,
                                URL = item.Type == "file" ? await CommonFunctions.GetPreSignedUrl(item.Documentname, CommonFunctions.AwsS3AccessKey, CommonFunctions.AwsS3SecretKey, CommonFunctions.AwsS3BucketName) : string.Empty,
                                Icon = item.Icon
                            });

                            if (message.IsFromWidget == true)
                            {
                                message.Sender = _context.Customers.Where(x => x.Id == item.Fromuserid).FirstOrDefault()?.Fullname;
                                message.Receiver = _context.Usermasters.Where(x => x.Userid == item.Touserid).FirstOrDefault()?.Firstname;
                                message.ToUserId = item.Fromuserid;//agent
                            }
                            else
                            {
                                message.Sender = _context.Usermasters.Where(x => x.Userid == item.Touserid).FirstOrDefault()?.Firstname;
                                message.Receiver = _context.Customers.Where(x => x.Id == item.Fromuserid).FirstOrDefault()?.Fullname;
                                message.ToUserId = item.Touserid;//agent

                            }
                            message.Sender = message.Type == ConversationTypes.System ? null : message.Sender;
                            ObjQueueConversationVM.ListConversationVM.Add(message);
                        }
                    }
                    if (ObjQueueConversationVM.ListConversationVM.Count > 0)
                    {
                        await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.SyncMessagesListener, ObjQueueConversationVM);
                    }
                }
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.SyncMessages, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.SyncMessages + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
