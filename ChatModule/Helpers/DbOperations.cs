using ChatModule.Common.ChatHub_Helpers;
using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace ChatModule.Helpers
{
    // TODO: Db related operations should be moved to their respective repository
    public class DbOperations
    {
        private readonly converzaContext _context;

        public DbOperations(converzaContext context)
        {
            _context = context;
        }

        // Channel 
        public Channel GetChannel(string channelId)
        {
            return _context.Channels.Where(x => x.Id == channelId).FirstOrDefault();
        }

        public Channel GetChannelbyPageId(string pageId)
        {
            _context.Channels.Where(x => x.ConfigId == pageId).FirstOrDefault();
            return _context.Channels.Where(x => x.ConfigId == pageId).FirstOrDefault();
        }

        // Groups
        public string GetGroupNameByChannelId(string channelId)
        {
            // TODO: This logic is broken. Channels dont have groups associated with them rather topics have channels assigned

            //return (from c in _context.Channels
            //        join g in _context.Usergroups on c.Groupid equals g.Usergroupid
            //        where c.Channelid == channelId
            //        select g.Groupname).FirstOrDefault();

            return "";
        }

        // Customer
        public Customer GetCustomer(long? customerId)
        {
            return _context.Customers.Where(x => x.Id == customerId).FirstOrDefault();
        }

        public Customer GetCustomerByConnection(string connectionId)
        {
            return _context.Customers.Where(x => x.Connectionid == connectionId).FirstOrDefault();
        }

        public void UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        // Conversation
        public Conversation GetConversation(long conversationId)
        {
            return _context.Conversations.Where(u => u.Conversationid == conversationId).FirstOrDefault();
        }

        public Conversation GetConversationByCustomerId(long customerId)
        {
            return _context.Conversations.Where(u => u.Customerid == customerId).FirstOrDefault();
        }

        public Conversation GetConversation(string conversationUId)
        {
            return _context.Conversations.Where(u => u.Conversationuid == conversationUId).FirstOrDefault();
        }

        public List<string> GetConversations(string conversationUId)
        {
            return _context.Conversations.Where(u => u.Conversationuid == conversationUId).Select(x => x.Conversationuid).ToList();
        }

        public Conversation GetConversation()
        {
            return _context.Conversations.FirstOrDefault();
        }

        public void AddConversation(Conversation conversation)
        {
            _context.Conversations.Add(conversation);
            _context.SaveChanges();
        }

        public int UpdateConversation(Conversation conversation)
        {
            _context.Conversations.Update(conversation);
            return _context.SaveChanges();
        }

        // Convesation details
        public Conversationdetail GetConversationDetail(long? toUserId, string conversationId)
        {
            return _context.Conversationdetails.Where(x => x.Touserid == toUserId && x.Conversationid == conversationId).FirstOrDefault();
        }

        public Conversationdetail GetConversationDetail(string conversationId)
        {
            return _context.Conversationdetails.Where(x => x.Conversationid == conversationId).FirstOrDefault();
        }

        public Conversationdetail GetLastConversationDetails(string conversationId)
        {
            return _context.Conversationdetails.Where(x => x.Conversationid == conversationId).ToList().OrderByDescending(x => x.Id).FirstOrDefault();
        }

        public List<Conversationdetail> GetConversationDetailById(long conversationDetailId, string conversationUId)
        {
            return _context.Conversationdetails.Where(x => x.Id <= conversationDetailId && (bool)x.IsSeen == false && x.Conversationid == conversationUId).ToList();
        }

        public Conversationdetail GetConversationDetailById(long conversationDetailId)
        {
            return _context.Conversationdetails.Where(x => x.Id == conversationDetailId).FirstOrDefault();
        }

        public void AddConversationDetail(Conversationdetail conversationdetail)
        {
            _context.Conversationdetails.Add(conversationdetail);
            _context.SaveChanges();
        }

        public int UpdateConversationDetail(List<Conversationdetail> conversationDetail)
        {
            _context.Conversationdetails.UpdateRange(conversationDetail);
            return _context.SaveChanges();
        }

        public List<Conversationdetail> GetQueuedConversationDetailsById(long conversationDetailId, long customerId)
        {
            return _context.Conversationdetails.Where(x => x.Id > conversationDetailId && x.Fromuserid == customerId && (bool)x.Sendtocustomer).ToList();
        }

        public List<UnSeenDataModel> GetUnSeenConversations()
        {
            List<UnSeenDataModel> ListUnSeenConversation = new List<UnSeenDataModel>();
            //bool? IsSeen = false;
            bool? Isfromwidget = true;

            // Original Condition
            //var UnSeenConversations = _context.Conversationdetails.Where(x => x.IsSeen == IsSeen && x.Isfromwidget == Isfromwidget).GroupBy(n => n.Conversationid)
            //             .Select(n => new
            //             {
            //                 ConversationUId = n.Key,
            //                 Count = n.Count()
            //             }).OrderBy(n => n.ConversationUId).ToList();

            var UnSeenConversations = _context.Conversationdetails.Where(x => x.Isfromwidget == Isfromwidget).GroupBy(n => n.Conversationid)
                         .Select(n => new
                         {
                             ConversationUId = n.Key,
                             Count = n.Count(s => s.IsSeen == false)
                         }).OrderBy(n => n.ConversationUId).ToList();

            if (UnSeenConversations.Count > 0)
            {
                foreach (var item in UnSeenConversations)
                {
                    UnSeenDataModel objUnSeenConversation = new UnSeenDataModel();
                    objUnSeenConversation.conversationUId = item.ConversationUId;
                    objUnSeenConversation.count = item.Count;

                    ListUnSeenConversation.Add(objUnSeenConversation);
                }
            }

            return ListUnSeenConversation;

        }

        public Conversationdetail GetConversationDetailByTempChatId(string tempChatId)
        {
            return _context.Conversationdetails.Where(x => x.TempChatId == tempChatId).FirstOrDefault();
        }

        // User Groups
        public Usergroup GetUserGroup(long? userGroupId)
        {
            return _context.Usergroups.Where(x => x.Usergroupid == userGroupId).FirstOrDefault();
        }

        public string GetUserGroupName(long? userGroupId)
        {
            return _context.Usergroups.Where(x => x.Usergroupid == userGroupId).Select(x => x.Groupname).FirstOrDefault();
        }

        public List<string> GetUserGroupNames()
        {
            return _context.Usergroups.Select(c => c.Groupname).ToList();
        }

        // User Master

        public List<Usermaster> GetUserMasterAll()
        {
            return _context.Usermasters.ToList();
        }

        public Usermaster GetUserMasterByUserId(long? userId)
        {
            return _context.Usermasters.Where(x => x.Userid == userId).FirstOrDefault();
        }

        public void UpdateUserMaster(Usermaster user)
        {
            _context.Usermasters.Update(user);
            _context.SaveChanges();
        }

        // User Role Mapping
        public Userrolemapping GetUserRoleMappingByUserId(long userId)
        {
            return _context.Userrolemappings.Where(x => x.Userid == userId).FirstOrDefault();
        }

        public bool IsSuperAdmin(long roleId)
        {
            return _context.Roleactionmappings.Where(x => x.Roleid == roleId).Select(x => x.Accesslevel == 0).FirstOrDefault();
        }

        public bool IsRestrictedAccess(long roleId)
        {
            return _context.Roleactionmappings.Where(x => x.Roleid == roleId).Select(x => x.Accesslevel == 2 && x.Actionid == 1).FirstOrDefault();
        }

        public bool IsGroupAdmin(long roleId)
        {
            return _context.Roleactionmappings.Where(x => x.Roleid == roleId).Select(x => x.Accesslevel == 1 && x.Actionid == 1).FirstOrDefault();
        }

        public List<Usergroup> GetUserGroupMappingListByUserId(long userId)
        {
            return _context.Usergroupmappings.Where(x => x.Userid == userId).Select(c => c.Usergroup).ToList();
        }

        public List<long> GetGroupAgentsByGroupId(long? groupId)
        {
            return _context.Usergroupmappings.Where(x => x.Usergroupid == groupId).Select(c => c.Userid).ToList();
        }

        public List<string> GetUserGroupNameMappingListByUserId(long userId)
        {
            return _context.Usergroupmappings.Where(x => x.Userid == userId).Select(x => x.Usergroup.Groupname).ToList();
        }

        public List<long> GetUserGroupMappingUserIdListByGroupUserId(long groupId) // Name needs simplification after moving this method to respective class
        {
            return _context.Usergroupmappings.Where(x => x.Usergroupid == groupId).Select(x => x.Userid).ToList();
        }

        public FbPage GetFbPageDetails(string pageId)
        {
            return _context.FbPages.Where(x => x.PageId == pageId).FirstOrDefault();
        }

        // FCM Notifications

        //if IsCustomer has true values than it will return customer config else it will return admin config
        public Fcmconfiguration GetFcmConfiguration(bool IsCustomer)
        {
            if(IsCustomer)
                return _context.Fcmconfigurations.Where(x => x.Iscustomer== IsCustomer).FirstOrDefault();
            else
                return _context.Fcmconfigurations.Where(x => x.Iscustomer == false).FirstOrDefault();
        }

        public int UpdateFcmNotificationsCount(long Id)
        {
            Fcmconfigurationscount fcmconfigurationscount = _context.Fcmconfigurationscounts.Where(x => x.Customerid == Id).FirstOrDefault();
            if (fcmconfigurationscount != null)
            {
                fcmconfigurationscount.NotificationsCount = fcmconfigurationscount.NotificationsCount + 1;
                _context.Fcmconfigurationscounts.Update(fcmconfigurationscount);
                _context.SaveChanges();

                return fcmconfigurationscount.NotificationsCount;
            }
            else
            {
                Fcmconfigurationscount objNew = new Fcmconfigurationscount();
                objNew.Customerid = Id;
                objNew.NotificationsCount = 1;
                _context.Fcmconfigurationscounts.Add(objNew);
                _context.SaveChanges();

                return objNew.NotificationsCount;
            }


        }

        public void ResetFcmNotificationsCount(long Id)
        {
            Fcmconfigurationscount fcmconfigurationscount = _context.Fcmconfigurationscounts.Where(x => x.Customerid == Id).FirstOrDefault();
            if (fcmconfigurationscount != null)
            {
                fcmconfigurationscount.NotificationsCount = 0;
                _context.Fcmconfigurationscounts.Update(fcmconfigurationscount);
                _context.SaveChanges();
            }
        }

        public Organization GetOrganization()
        {
            return _context.Organizations.FirstOrDefault();
        }

        public Organization GetOrganizationById(int organizationId)
        {
            return _context.Organizations.Where(x => x.Id == organizationId).FirstOrDefault();
        }


    }
}
