using System.Linq.Expressions;

namespace simpleHospitalJWT.Interface.IRepositries
{
    public interface IGenericRepository<T> where T : class
    {
        Task AddAsync(T Entity);
        Task SaveChangesAsync();
        Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}
