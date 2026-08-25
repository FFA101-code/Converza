using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class ChatRepository : IGenericRepository<MessageViewModel>
    {
        private converzaContext _context = null;
        public ChatRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<MessageViewModel> FirstWithFilter(object Id)
        {
            MessageViewModel messageViewModel = new MessageViewModel();
            var conversation = await _context.Conversations.Where(x => x.Customerid == (long)Id).FirstOrDefaultAsync();
            if (conversation != null) 
            {
                messageViewModel.ConversationId = conversation.Conversationid;
                messageViewModel.ConversationUid = conversation.Conversationuid;                
            }
            return messageViewModel;
        }

        public Task<int> Insert(MessageViewModel entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> InsertRange(IEnumerable<MessageViewModel> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MessageViewModel>> List()
        {
            List<MessageViewModel> conversationList = new List<MessageViewModel>();

            try
            {
                var chats = await _context.Conversations.ToListAsync();

                string ConversationUid = "";
                if (chats.Count>0 )
                {
                    foreach (var item in chats)
                    {
                        MessageViewModel conversation = new MessageViewModel();
                        Customer customer = _context.Customers.Where(x => x.Id == item.Customerid).FirstOrDefault();

                        conversation.FromUserId = item.Agentid??0;
                        conversation.ToUserId = item.Agentid??0;
                        conversation.GroupId = item.Groupid??0;
                        conversation.ConversationId = item.Conversationid;
                        conversation.Content = item.Content;
                        conversation.Timestamp = Convert.ToDateTime(item.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));//item.Timestamp;
                        conversation.CustomerId = item.Customerid ?? 0;
                        conversation.CustomerName = string.IsNullOrEmpty(customer.Fullname)?"":customer.Fullname;
                        conversation.CustomerEmail = string.IsNullOrEmpty(customer.Emailaddress)?"":customer.Emailaddress;
                        conversation.Sender = _context.Usermasters.Where(x => x.Userid == item.Agentid).FirstOrDefault()?.Username;
                        conversation.Sender = string.IsNullOrEmpty(conversation.Sender) ? "" : conversation.Sender;
                        conversation.Source = string.IsNullOrEmpty(item.Source)?"":item.Source;
                        conversation.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.Groupid).FirstOrDefault()?.Groupname;
                        conversation.GroupName = string.IsNullOrEmpty(conversation.GroupName) ? "" : conversation.GroupName;
                        conversation.ForwardedTo = ""; // need to impliment
                        conversation.ConversationUid = item.Conversationuid;
                        ConversationUid = item.Conversationuid;
                        conversation.ConversationType = string.IsNullOrEmpty(item.ConversationType)?"":item.ConversationType;
                        conversation.PageId = string.IsNullOrEmpty(item.PageId) ? "" : item.PageId;
                        conversation.PageName = string.IsNullOrEmpty(item.PageName) ? "" : item.PageName;
                        conversation.Status = item.Status;
                        conversation.IsResolved = item.IsResolved??false;
                        conversation.IsSeen = item.IsSeen;
                        conversation.Count = await GetUnSeenConversationsCount(false, item.Conversationuid,true);
                        conversation.Caption = item.Caption;
                        conversationList.Add(conversation);

                    }

                    //conversationList.Sort((x, y) => y.Timestamp.CompareTo(x.Timestamp));
                    conversationList = conversationList.OrderByDescending(x => x.ConversationId).ToList();

                }
                else 
                {
                    conversationList.Add(new MessageViewModel { 
                    ErrorCode = "001"
                    });
                }
            }
            catch (Exception ex)
            {
                conversationList.Add(new MessageViewModel
                {
                    ErrorCode = "002"
                });
            }

            return conversationList;
        }

        public async Task<List<MessageViewModel>> ListWithFilter(object Id)
        {
            List<MessageViewModel> conversationList = new List<MessageViewModel>();
            try
            {
                // Get all role Ids list
                var roleIdsList = _context.Userrolemappings.Where(x => x.Userid == (long)Id).Select(x => x.Role.Roleid).ToList();

                // Check if restricted access or group access
                var restrictedAccess = _context.Roleactionmappings.Where(x => roleIdsList.Contains(x.Roleid)).Select(x => x.Accesslevel == 2 && x.Actionid == 1).FirstOrDefault();
                var groupAccess = _context.Roleactionmappings.Where(x => roleIdsList.Contains(x.Roleid)).Select(x => x.Accesslevel == 1 && x.Actionid == 1).FirstOrDefault();

                // Get all user group mappings
                var mappedgroups = await _context.Usergroupmappings.ToListAsync();

                // Get all groups ids
                var groupIds = mappedgroups.Where(x => x.Userid == (long)Id).Select(x => x.Usergroupid).ToList();

                // Select all conversation conversations
                var Conversations = await _context.Conversations.ToListAsync();

                // Select all conversations assigned to group or agent or all unassigned
                var data = Conversations.Where(x => groupIds.Contains((long)x.Groupid) || x.Agentid == (long)Id || (x.Groupid == 0 & x.Agentid == 0)).ToList();

                // Select conversation id field
                var conversationIds = data.Select(x => x.Conversationid).ToList();

                if (restrictedAccess) // Restricted Access
                {
                    Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id).ToList();
                }
                else if (groupAccess) // Group level Access
                {
                    Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) || x.Agentid == (long)Id).ToList();
                }
                else // Standard Agent Access
                {
                    if (Conversations.Where(x => conversationIds.Contains(x.Conversationid) && (x.Agentid == (long)Id && x.Isagentreplied)).ToList().Count > 0)
                    {
                        Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id || (x.Isagentreplied == false && x.Agentid == 0)).ToList();
                    }
                    else if (Conversations.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id).ToList().Count > 0)
                    {
                        Conversations = data.Where(x => conversationIds.Contains(x.Conversationid) && x.Agentid == (long)Id || x.Isagentreplied == false).ToList();
                    }
                    else
                    {
                        Conversations = Conversations.Where((x => conversationIds.Contains(x.Conversationid) && (x.Agentid == null || x.Agentid == 0))).ToList();
                    }
                }

                if (Conversations.Count>0)
                {
                    CommonFunctions.CommonFunctions.WriteRequestLog("Conversation Counts", "Conversations " + Conversations.Count());

                    foreach (var item in Conversations)
                    {
                        MessageViewModel conversation = new MessageViewModel();
                        Customer customer = _context.Customers.Where(x => x.Id == item.Customerid).FirstOrDefault();

                        conversation.FromUserId = item.Agentid??0;
                        conversation.ToUserId = item.Agentid??0;
                        conversation.GroupId = item.Groupid??0;
                        conversation.ConversationId = item.Conversationid;
                        conversation.Content = item.Content;
                        conversation.Timestamp = Convert.ToDateTime(item.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));//item.Timestamp;
                        conversation.CustomerId = item.Customerid??0;
                        conversation.CustomerName = string.IsNullOrEmpty(customer.Fullname)?"":customer.Fullname;
                        conversation.CustomerEmail = string.IsNullOrEmpty(customer.Emailaddress)?"":customer.Emailaddress;
                        conversation.Sender = _context.Usermasters.Where(x => x.Userid == item.Agentid).FirstOrDefault()?.Username??"";
                        conversation.Source = string.IsNullOrEmpty(item.Source)?"":item.Source;
                        conversation.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.Groupid).FirstOrDefault()?.Groupname??"";
                        conversation.ForwardedTo = ""; // need to impliment
                        conversation.ConversationUid = item.Conversationuid;
                        conversation.ConversationType = item.ConversationType??"";
                        conversation.PageId = item.PageId??"";
                        conversation.PageName = item.PageName??"";
                        conversation.Status = item.Status;
                        conversation.IsResolved = item.IsResolved??false;
                        conversation.IsSeen = item.IsSeen;
                        conversation.Count = await GetUnSeenConversationsCount(false, item.Conversationuid, true);
                        conversation.Caption = item.Caption;
                        conversationList.Add(conversation);
                    }

                    conversationList.Sort((x, y) => y.Timestamp.CompareTo(x.Timestamp));

                }
                else
                {
                    conversationList.Add(new MessageViewModel
                    {
                        ErrorCode = "001"
                    });
                }
            }
            catch (Exception ex)
            {
                conversationList.Add(new MessageViewModel
                {
                    ErrorCode = "002"
                });
            }

            return conversationList;
        }

        public async Task<int> Update(MessageViewModel entity)
        {
            try
            {
                var conversationDetails = _context.Conversations.Where(x => x.Conversationuid == entity.ConversationUid).FirstOrDefaultAsync().Result;
                if (conversationDetails != null)
                {
                    conversationDetails.Status = entity.Status;
                    _context.Conversations.Update(conversationDetails);
                    await _context.SaveChangesAsync();
                    return 1;
                }
                else
                    return 0;
            }
            catch (Exception ex)
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Chat Repository - Update", ex);
                return 0;
            };
        }
       
        public Task<int> UpdateRange(IEnumerable<MessageViewModel> entity)
        {
            throw new NotImplementedException();
        }

        //gettig the count of unseen conversations via Uid
        private async Task<int> GetUnSeenConversationsCount(bool? IsSeen,string ConversationUId,bool? Isfromwidget)
        {
            int UnSeencount = 0;
            var UnSeenConversations = await _context.Conversationdetails.Where(x => x.IsSeen == IsSeen && x.Conversationid== ConversationUId && x.Isfromwidget==Isfromwidget).GroupBy(n => n.Conversationid)
                         .Select(n => new
                         {
                             Count = n.Count()
                         }).ToListAsync();

            if (UnSeenConversations.Count > 0)
            {
                foreach (var item in UnSeenConversations)
                {

                    UnSeencount += item.Count;

                }
            }
            return UnSeencount;

        }



    }
}
