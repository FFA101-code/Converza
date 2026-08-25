using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DataAccessLayer.Respositires
{
    public interface IMapperRepository<T> where T : class
    {
        Task<List<T>> ListWithFilter(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> List();
    }
}
