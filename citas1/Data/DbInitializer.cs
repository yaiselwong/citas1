namespace citas1.Data
{
    using Citas1.Shared.Models;
    using Microsoft.EntityFrameworkCore;

    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            await db.Database.MigrateAsync();

            // ADMIN
            if (!await db.AdminUsers.AnyAsync())
            {
                db.AdminUsers.Add(new AdminUser
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    IsActive = true
                });
            }

            // USERS
            if (!await db.AppUsers.AnyAsync())
            {
                db.AppUsers.AddRange(
                    new AppUser
                    {
                        Username = "user1",
                        Email = "user1@test.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                        IsActive = true
                    },
                    new AppUser
                    {
                        Username = "user2",
                        Email = "user2@test.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                        IsActive = true
                    }
                );
            }

            await db.SaveChangesAsync();
        }
    }
}
