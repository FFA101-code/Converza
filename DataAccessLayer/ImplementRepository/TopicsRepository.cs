using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using DataAccessLayer.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;

namespace DataAccessLayer.ImplementRepository
{
    public class TopicsRepository : ITopicsRepository
    {
        private converzaContext _context = null;
        private readonly ITenantService _tenantService;

        public TopicsRepository(converzaContext _context, ITenantService tenantService)
        {
            this._context = _context;
            _tenantService = tenantService;
        }

        public async Task<int> AddTopic(TopicsVM topicsVM)
        {
            int result;
            try
            {
                var Organization = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                Topic topic = new Topic();
                //topic.ChannelId = topicsVM.ChannelId;
                topic.Organizationid = Organization.Id;
                topic.GroupId = topicsVM.GroupId;
                topic.BotId = topicsVM.BotId;
                topic.Name = topicsVM.Name;
                topic.Message = topicsVM.Message;
                //topic.ProfilePic = topicsVM.ProfilePic;
                topic.IsGroupAssigned = topicsVM.IsGroupAssigned;
                topic.TopicVisibility = topicsVM.TopicVisibility;
                topic.CustomText = topicsVM.CustomText;
                topic.IsTriggerBot = topicsVM.IsTriggerBot;
                topic.BotSchedule = topicsVM.BotSchedule;
                topic.IsActive = topicsVM.IsActive;

                await _context.Topics.AddAsync(topic);
                result = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                result = 2;
            }
            return result;
        }

        public async Task<int> UpdateTopic(TopicsVM topicsVM)
        {
            int result;

            try
            {
                var topic = await _context.Topics.Where(x => x.TopicId == topicsVM.TopicId).FirstOrDefaultAsync();
                if (topic != null)
                {
                    //topic.ChannelId = String.IsNullOrEmpty(topicsVM.ChannelId) ? topic.ChannelId : topicsVM.ChannelId;
                    topic.GroupId = topicsVM.GroupId == 0 ? topic.GroupId : topicsVM.GroupId;
                    topic.BotId = topicsVM.BotId == 0 ? topic.BotId : topicsVM.BotId;
                    topic.Name = String.IsNullOrEmpty(topicsVM.Name)?topic.Name:topicsVM.Name;
                    topic.Message = String.IsNullOrEmpty(topicsVM.Message) ? topic.Message : topicsVM.Message;
                    //topic.ProfilePic = String.IsNullOrEmpty(topicsVM.ProfilePic) ? topic.ProfilePic : topicsVM.ProfilePic;
                    topic.IsGroupAssigned = topicsVM.IsGroupAssigned;
                    topic.TopicVisibility = topicsVM.TopicVisibility;
                    topic.CustomText = String.IsNullOrEmpty(topicsVM.CustomText) ? topic.CustomText : topicsVM.CustomText;
                    topic.IsTriggerBot = topicsVM.IsTriggerBot;
                    topic.BotSchedule = topicsVM.BotSchedule;
                    topic.IsActive = topicsVM.IsActive;

                     _context.Topics.Update(topic);
                    result = await _context.SaveChangesAsync();
                }
                else
                {
                    result = 0;
                }

            }
            catch (Exception ex)
            {
                result = 2;
            }

            return result;
        }

        public async Task<List<TopicsVM>> GetAllTopics()
        {
            List<TopicsVM> objReturn = new List<TopicsVM>();

            try
            {
                var topicsList =await _context.Topics.ToListAsync();
                if (topicsList.Count > 0)
                {
                    foreach (var item in topicsList)
                    {
                        TopicsVM topic = new TopicsVM();
                        topic.TopicId = item.TopicId;
                        // topic.ChannelId = item.ChannelId;
                        topic.GroupId = item.GroupId;
                        topic.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.GroupId).Select(x => x.Groupname).FirstOrDefault();
                        topic.BotId = item.BotId;
                        topic.Name = item.Name;
                        topic.Message = item.Message;
                        //topic.ProfilePic = item.ProfilePic;
                        topic.IsGroupAssigned = item.IsGroupAssigned;
                        topic.TopicVisibility = item.TopicVisibility;
                        topic.CustomText = item.CustomText;
                        topic.IsTriggerBot = item.IsTriggerBot;
                        topic.BotSchedule = item.BotSchedule;
                        topic.IsActive = item.IsActive;
                        objReturn.Add(topic);
                    }
                }
            }
            catch (Exception ex)
            { }

            return objReturn;
        }

        public async Task<TopicsVM> GetTopicById(long topicId)
        {
            TopicsVM topic = new TopicsVM();
            try
            {
                var filteredTopic =await _context.Topics.Where(x => x.TopicId == topicId).FirstOrDefaultAsync();
                if (filteredTopic != null)
                {
                   // topic.ChannelId = filteredTopic.ChannelId;
                    topic.GroupId = filteredTopic.GroupId;
                    topic.GroupName = _context.Usergroups.Where(x => x.Usergroupid == filteredTopic.GroupId).Select(x => x.Groupname).FirstOrDefault();
                    topic.BotId = filteredTopic.BotId;
                    topic.Name = filteredTopic.Name;
                    topic.Message = filteredTopic.Message;
                    //topic.ProfilePic = filteredTopic.ProfilePic;
                    topic.IsGroupAssigned = filteredTopic.IsGroupAssigned;
                    topic.TopicVisibility = filteredTopic.TopicVisibility;
                    topic.CustomText = filteredTopic.CustomText;
                    topic.IsTriggerBot = filteredTopic.IsTriggerBot;
                    topic.BotSchedule = filteredTopic.BotSchedule;
                    topic.IsActive = filteredTopic.IsActive;
                    topic.TopicId = filteredTopic.TopicId;
                }
            }
            catch (Exception ex)
            { }
            return topic;
        }

        public async Task<bool> UpdateTopicStatus(long TopicId, bool IsActive)
        {
            var filteredTopic =await _context.Topics.Where(x => x.TopicId == TopicId).FirstOrDefaultAsync();
            if (filteredTopic != null)
            {
                filteredTopic.IsActive = IsActive;
                _context.Topics.Update(filteredTopic);

                int resp = _context.SaveChanges();
                if (resp == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        public async Task<List<TopicsVM>> GetTopicsByUID_old(string ConversationUId)
        {
            List<TopicsVM> objReturn = new List<TopicsVM>();

            try
            {
                var conversation = await _context.Conversations.Where(x => x.Conversationuid == ConversationUId).FirstOrDefaultAsync();
                if (conversation == null)
                {
                    var Organization = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                    var topicsList = await _context.Topics.Where(x => x.Organizationid == Organization.Id && x.IsActive == true).ToListAsync();
                    if (topicsList.Count > 0)
                    {
                        foreach (var item in topicsList)
                        {
                            TopicsVM topic = new TopicsVM();
                            topic.TopicId = item.TopicId;
                            //topic.ChannelId = item.ChannelId;
                            topic.GroupId = item.GroupId;
                            topic.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.GroupId).Select(x => x.Groupname).FirstOrDefault();
                            topic.BotId = item.BotId;
                            topic.Name = item.Name;
                            topic.Message = item.Message;
                            //topic.ProfilePic = item.ProfilePic;
                            topic.IsGroupAssigned = item.IsGroupAssigned;
                            topic.TopicVisibility = item.TopicVisibility;
                            topic.CustomText = item.CustomText;
                            topic.IsTriggerBot = item.IsTriggerBot;
                            topic.BotSchedule = item.BotSchedule;
                            topic.IsActive = item.IsActive;
                            topic.ErrorCode = 1;
                            objReturn.Add(topic);
                        }
                    }
                    else
                    {
                        objReturn.Add(new TopicsVM
                        {
                            ErrorCode = 2
                        });
                    }
                }
               else  if (conversation.IsResolved ?? false)
                {
                    var Organization = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                    var topicsList = await _context.Topics.Where(x => x.Organizationid == Organization.Id && x.IsActive == true).ToListAsync();
                    if (topicsList.Count > 0)
                    {
                        foreach (var item in topicsList)
                        {
                            TopicsVM topic = new TopicsVM();
                            topic.TopicId = item.TopicId;
                            //topic.ChannelId = item.ChannelId;
                            topic.GroupId = item.GroupId;
                            topic.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.GroupId).Select(x => x.Groupname).FirstOrDefault();
                            topic.BotId = item.BotId;
                            topic.Name = item.Name;
                            topic.Message = item.Message;
                            //topic.ProfilePic = item.ProfilePic;
                            topic.IsGroupAssigned = item.IsGroupAssigned;
                            topic.TopicVisibility = item.TopicVisibility;
                            topic.CustomText = item.CustomText;
                            topic.IsTriggerBot = item.IsTriggerBot;
                            topic.BotSchedule = item.BotSchedule;
                            topic.IsActive = item.IsActive;
                            topic.ErrorCode = 1;
                            objReturn.Add(topic);
                        }
                    }
                    else
                    {
                        objReturn.Add(new TopicsVM
                        {
                            ErrorCode = 2
                        });
                    }
                }

                else
                {
                    objReturn.Add(new TopicsVM
                    {
                        ErrorCode = 2
                    });
                }

            }
            catch (Exception ex)
            {
                objReturn.Add(new TopicsVM
                {
                    ErrorCode = 3
                });
            }

            return objReturn;
        }

        public async Task<TopicsDetailVM> GetTopicsByUID(string ConversationUId)
        {
            TopicsDetailVM objReturn = new TopicsDetailVM();
            objReturn.TopicList = new List<TopicList>();

            try
            {
                var conversation = await _context.Conversations.Where(x => x.Conversationuid == ConversationUId).FirstOrDefaultAsync();

                objReturn.status = conversation?.IsResolved??true;
                var Organization = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                var topicsList = await _context.Topics.Where(x => x.Organizationid == Organization.Id && x.IsActive == true).ToListAsync();
                if (topicsList.Count > 0)
                {
                    foreach (var item in topicsList)
                    {
                        TopicList topic = new TopicList();
                        topic.TopicId = item.TopicId;
                        topic.GroupId = item.GroupId;
                        topic.GroupName = _context.Usergroups.Where(x => x.Usergroupid == item.GroupId).Select(x => x.Groupname).FirstOrDefault();
                        topic.BotId = item.BotId;
                        topic.Name = item.Name;
                        topic.Message = item.Message;
                        topic.IsGroupAssigned = item.IsGroupAssigned;
                        topic.TopicVisibility = item.TopicVisibility;
                        topic.CustomText = item.CustomText;
                        topic.IsTriggerBot = item.IsTriggerBot;
                        topic.BotSchedule = item.BotSchedule;
                        topic.IsActive = item.IsActive;
                        topic.ErrorCode = 1;
                        objReturn.TopicList.Add(topic);
                    }
                }
                else
                {
                    objReturn.TopicList.Add(new TopicList
                    {
                        ErrorCode = 2
                    });
                }

            }
            catch (Exception ex)
            {
                objReturn.TopicList.Add(new TopicList
                {
                    ErrorCode = 3
                });
            }

            return objReturn;
        }
    }

}
