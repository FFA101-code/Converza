using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ViewModels.UserManagment;

namespace DataAccessLayer.CommonRepository
{
    public interface IGroupAgentsRepository
    {
        Task<List<GroupAgentsVM>> ListWithFilter(long groupId);
        Task<List<GroupAgentsVM>> ListWithFilter(long groupId, long userId);
    }
}
