using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        //private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) : base(context)
        {
            //_context = context;
        }
        public async Task<User> CreateUserAsync(User user)
        {
            _dbSet.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserByVerificationCodeAsync(string email,string verificationCode)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.VerificationCode == verificationCode && u.Email == email);
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email); //Email = u.Email ?? string.Empty
        }

        public async Task UpdateUserAsync(User user)
        {
            _dbSet.Update(user);
            await _context.SaveChangesAsync();
        }
        // ✅ New method to upload/update profile photo
        public async Task<User?> UploadProfilePhotoAsync(Guid userId, string photoPath)
        {
            var user = await _dbSet.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;

            user.FilePath = photoPath;
            _dbSet.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}
