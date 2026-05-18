using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using ElectronicsStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ElectronicsStoreDbContext _context;

        public UserRepository(ElectronicsStoreDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Username == username);
        }

        public async Task<bool> ExistsAsync(string username, string email)
        {
            return await _context.Users
                .AsNoTracking()
                .AnyAsync(user => user.Username == username || user.Email == email);
        }

        public async Task<User> CreateAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
