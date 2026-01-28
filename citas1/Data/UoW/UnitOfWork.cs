using citas1.Data.Repository;
using Citas1.Shared.Models;

namespace citas1.Data.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IGenericRepository<Product> Products { get; }

        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            Products = new GenericRepository<Product>(_db);
        }

        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
