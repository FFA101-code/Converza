using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccessLayer.CommonRepository;
using ViewModels.Common;
using Microsoft.Extensions.Options;

namespace DataAccessLayer.ImplementRepository
{
    public class ConversationDetailRepository : IGenericRepository<ConversationVM>
    {
        private converzaContext _context = null;
        private readonly IOptions<AppSettings> _appSettings;

        public ConversationDetailRepository(converzaContext _context, IOptions<AppSettings> appSettings)
        {
            this._context = _context;
            this._appSettings = appSettings;
        }
      
        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<ConversationVM> FirstWithFilter(object Id)
        {
            ConversationVM conversationVM = new ConversationVM();
            var result = await _context.Conversationdetails.Where(x => x.Conversationid == (string)Id).OrderByDescending(x=> x.Id).FirstOrDefaultAsync();
            if (result != null) 
            {
                conversationVM.Content = result.Content;
                conversationVM.Timestamp = Convert.ToDateTime(result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));//result.Timestamp;
                conversationVM.CustomerId = result.Fromuserid;
                conversationVM.ConversationUid = result.Conversationid;
                conversationVM.ToUserId = result.Touserid;
                conversationVM.GroupId = result.Groupid;
                conversationVM.IsFromWidget = result.Isfromwidget;
                conversationVM.Tiggerevent = result.Tiggerevent;
                conversationVM.Type = result.Type;
                conversationVM.Caption = result.Caption;
                conversationVM.TempChatId = result.TempChatId;
            }
            return conversationVM;
        }

        public async Task<int> Insert(ConversationVM entity)
        {
            int result = 0;
            try
            {
                Conversation _Conversation = new Conversation();
                _Conversation.Content = entity.Content;
                _Conversation.Groupid = entity.GroupId;
                _Conversation.Agentid = entity.FromUserId;
                _Conversation.Timestamp = DateTime.Now;
                _Conversation.Source = entity.Type;
                _Conversation.Forwardedto = entity.ForwardedTo;
                _context.Conversations.Add(_Conversation);
                result = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public async Task<int> InsertRange(IEnumerable<ConversationVM> entity)
        {
            List<Conversationdetail> conversationList = new List<Conversationdetail>();
            var conv = _context.Conversationdetails.Where(x => x.Conversationid == entity.First().ConversationUid).FirstOrDefault();

            if (conv != null)
            {
                foreach (var conversation in entity)
                {
                    Conversationdetail conversationDetails = new Conversationdetail();

                    conversationDetails.Conversationid = conv.Conversationid;
                    conversationDetails.Content = conversation.Content;
                    conversationDetails.Fromuserid = conv.Touserid;// conv.Fromuserid;
                    conversationDetails.Touserid = conv.Fromuserid;// conv.Touserid;
                    conversationDetails.Timestamp = conversation.Timestamp;
                    conversationDetails.Isfromwidget = conv.Isfromwidget;
                    conversationDetails.Tiggerevent = conv.Tiggerevent;
                    conversationDetails.Groupid = conv.Groupid;
                    conversationDetails.Type = conv.Type;
                    //conversationDetails.Documentorignalname = conversation.Documentorignalname;
                    //conversationDetails.Documentname = conversation.Documentname;
                    
                    conversationList.Add(conversationDetails);
                }              

                _context.Conversationdetails.AddRange(conversationList);
                return await _context.SaveChangesAsync();

            }
            else
            {
                return 0;
            }
        }

        public Task<IEnumerable<Conversationdetail>> List()
        {
            throw new NotImplementedException();
        }

        public async Task<List<ConversationVM>> ListWithFilter(object Id)
        {
            List<ConversationVM> messageList = new List<ConversationVM>();
            try
            {
                var subConversations = await _context.Conversationdetails.Where(x => x.Conversationid == Id.ToString() && x.Type != "customer").OrderByDescending(x => x.Id).ToListAsync();

                if (subConversations.Count > 0)
                {
                    foreach (var item in subConversations)
                    {
                        ConversationVM message = new ConversationVM();
                        message.Id = item.Id;
                        message.Content = item.Content;
                        message.Timestamp = Convert.ToDateTime(item.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")); //item.Timestamp;
                        message.CustomerId = item.Fromuserid;
                        message.ConversationUid = item.Conversationid;
                        //message.ToUserId = item.Fromuserid;//customer
                        // message.ToUserId = item.Touserid;//agent
                        message.IsFromWidget = item.Isfromwidget;
                        message.Tiggerevent = item.Tiggerevent;
                        message.Type = item.Type;
                        message.GroupId = item.Groupid;
                        message.IsSeen = item.IsSeen;
                        message.Caption = item.Caption;
                        message.files = new List<Files>();
                        message.files.Add(new Files
                        {
                            DocumentName = item.Documentorignalname, //item.Documentname,
                            Type = item.DocumentType,
                            URL = item.Type == "file" ? await CommonFunctions.CommonFunctions.GetPreSignedUrl(item.Documentname, _appSettings.Value.AwsS3AccessKey, _appSettings.Value.AwsS3SecretKey, _appSettings.Value.AwsS3BucketName) : string.Empty,
                            Icon = item.Icon
                        });

                        if (message.IsFromWidget == true)
                        {
                            message.Sender = _context.Customers.Where(x => x.Id == item.Fromuserid).FirstOrDefault()?.Fullname;
                            message.Receiver = _context.Usermasters.Where(x => x.Userid == item.Touserid).FirstOrDefault()?.Firstname;
                            //message.ToUserId = item.Touserid;//customer
                            message.ToUserId = item.Fromuserid;//agent
                        }
                        else
                        {
                            message.Sender = _context.Usermasters.Where(x => x.Userid == item.Touserid).FirstOrDefault()?.Firstname;
                            message.Receiver = _context.Customers.Where(x => x.Id == item.Fromuserid).FirstOrDefault()?.Fullname;
                            // message.ToUserId = item.Touserid;//customer
                            message.ToUserId = item.Touserid;//agent

                        }
                        message.Sender = message.Type == "system" ? null : message.Sender;
                        message.TempChatId = item.TempChatId;
                        message.SendToCustomer = (item.Sendtocustomer == null || item.Sendtocustomer == false) ? false: true;
                        messageList.Add(message);
                    }
                }
                else
                {
                    messageList.Add(new ConversationVM
                    {
                        ErrorCode = "001"
                    });
                }
            }
            catch (Exception ex)
            {
                messageList.Add(new ConversationVM
                {
                    ErrorCode = "002"
                });
            }
            
            return messageList;
        }

        public Task<int> Update(ConversationVM entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateRange(IEnumerable<ConversationVM> entity)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<ConversationVM>> IGenericRepository<ConversationVM>.List()
        {
            throw new NotImplementedException();
        }
       
    }
}
