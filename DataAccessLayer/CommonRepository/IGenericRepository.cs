using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.CommonRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> List();
        Task<T> FirstWithFilter(object Id);
        Task<List<T>> ListWithFilter(object Id);
        Task<int> Insert(T entity);
        Task<int> Delete(object Id);
        Task<int> Update(T entity); 
        Task<int> UpdateRange(IEnumerable<T> entity);
        Task<int> InsertRange(IEnumerable<T> entity);
        Task<int> DeleteRange(List<long> userIds);
    }
}
