using Citas1.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace citas1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = default!;
    }
}
