using citas1.Data.Repository;
using Citas1.Shared.Models;

namespace citas1.Data.UoW
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Product> Products { get; }

        IGenericRepository<AdminUser> AdminUsers { get; }
        IGenericRepository<AppUser> AppUsers { get; }

        Task<int> SaveAsync();
    }
}
