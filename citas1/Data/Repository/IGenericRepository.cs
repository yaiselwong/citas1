namespace citas1.Data.Repository
{
    using System.Linq.Expressions;

    public interface IGenericRepository<T> where T : class
    {
        Task<T> AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null);
        IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null);

        Task<List<T>> FromSqlAsync(FormattableString query);
    }

}
