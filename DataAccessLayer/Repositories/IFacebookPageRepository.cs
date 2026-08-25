using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface IFacebookPageRepository
    {

        Task<FbPageVM> FirstWithFilter(object Id);
        Task<int> InsertRange(IEnumerable<FbPageVM> entity);
        Task<IEnumerable<FbPageVM>> List();
        Task<int> Delete(int Id);
        Task<int> UpdateFacebookPageStatus(int Id, bool IsActive);
       // Task<int> Number(int id);
    }
}
