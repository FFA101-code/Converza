using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface IConversationsCountRepository
    {
        Task<List<ConversationsCountVM>> ListWithFilter(object Id, bool isAdmin);
       

    }
}
