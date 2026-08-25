using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;

namespace DataAccessLayer.Repositories
{
    public interface ITopicsRepository
    {
        Task<int> AddTopic(TopicsVM topicsVM);
        Task<TopicsVM> GetTopicById(long topicId);
        Task<List<TopicsVM>> GetAllTopics();
        Task<bool> UpdateTopicStatus(long TopicId, bool IsActive);
        Task<int> UpdateTopic(TopicsVM topicsVM);
        Task<TopicsDetailVM> GetTopicsByUID(string ConversationUId);


    }
}
