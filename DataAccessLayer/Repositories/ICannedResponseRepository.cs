using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface ICannedResponseRepository
    {
        Task<List<CannedResponseVM>> GetAll(long userId);
        Task<List<CannedResponseVM>> Search(string query, long userId);
        Task<int> Save(CannedResponseVM model);
        Task<int> Delete(long id);
        Task<List<CannedResponseCategoryVM>> GetCategories();
        Task<int> SaveCategory(CannedResponseCategoryVM model);
    }
}
