using Microsoft.EntityFrameworkCore;
using simpleHospitalJWT.DataAccess.Context;
using simpleHospitalJWT.Interface.IRepositries;
using System.Linq.Expressions;

namespace simpleHospitalJWT.DataAccess.Repositries
{
    public class BaseRepository<T>:IGenericRepository<T> where T : class
    {
        protected AppDbContext _context;
        public BaseRepository(AppDbContext context) 
        {
                _context = context;
        }
        public async Task AddAsync(T Entity)
        {
            await _context.Set<T>().AddAsync(Entity);

        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<IList<T>> FindAsync(Expression<Func<T,bool>> predicate)
        {
           return  await _context.Set<T>().Where(predicate).ToListAsync();
        }

    }
}
