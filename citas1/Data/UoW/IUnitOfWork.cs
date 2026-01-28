using citas1.Data.Repository;
using Citas1.Shared.Models;

namespace citas1.Data.UoW
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Product> Products { get; }

        Task<int> SaveAsync();
    }
}
