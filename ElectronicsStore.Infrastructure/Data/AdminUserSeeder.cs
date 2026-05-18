using ElectronicsStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BCryptNet = BCrypt.Net.BCrypt;

namespace ElectronicsStore.Infrastructure.Data
{
    public static class AdminUserSeeder
    {
        private const string AdminEmail = "admin@store.com";
        private const string AdminUsername = "admin";
        private const string AdminPassword = "Admin123!";

        public static async Task SeedAsync(ElectronicsStoreDbContext context)
        {
            if (await context.Users.AnyAsync(user => user.Email == AdminEmail))
            {
                return;
            }

            // Store only a BCrypt hash; the plain password is used once for initial bootstrap.
            await context.Users.AddAsync(new User
            {
                Username = AdminUsername,
                Email = AdminEmail,
                PasswordHash = BCryptNet.HashPassword(AdminPassword),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync();
        }
    }
}
