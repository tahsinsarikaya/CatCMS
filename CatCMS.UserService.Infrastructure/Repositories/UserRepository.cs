using CatCMS.UserService.Domain.Entities;
using CatCMS.UserService.Domain.Enums;
using CatCMS.UserService.Domain.Exceptions;
using CatCMS.UserService.Domain.Interfaces;
using CatCMS.UserService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.UserService.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .Where(u => u.Status != UserStatus.Deleted)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Status != UserStatus.Deleted);
        }

        public async Task<User> CreateAsync(User user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedDate = DateTime.UtcNow;
            user.Status = UserStatus.Active;

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            user.UpdatedDate = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user is null)
                throw new UserNotFoundException(id);

            user.Status = UserStatus.Deleted;
            user.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == id && u.Status != UserStatus.Deleted);
        }

        public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email
                            && u.Status != UserStatus.Deleted
                            && (excludeId == null || u.Id != excludeId));
        }
    }
}