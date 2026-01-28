namespace citas1.Data.Repository
{
    using Microsoft.EntityFrameworkCore;
    using System.Linq.Expressions;

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _db;

        public GenericRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<T> AddAsync(T entity)
        {
            var entry = await _db.Set<T>().AddAsync(entity);
            return entry.Entity;
        }

        public void Update(T entity)
        {
            _db.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _db.Set<T>().Remove(entity);
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _db.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
        {
            var query = _db.Set<T>().AsQueryable();
            if (predicate != null)
                query = query.Where(predicate);

            return await query.ToListAsync();
        }

        public IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null)
        {
            var query = _db.Set<T>().AsQueryable();
            if (predicate != null)
                query = query.Where(predicate);

            return query;
        }

        public async Task<List<T>> FromSqlAsync(FormattableString query)
        {
            return await _db.Set<T>()
                .FromSqlInterpolated(query)
                .ToListAsync();
        }
    }

}
