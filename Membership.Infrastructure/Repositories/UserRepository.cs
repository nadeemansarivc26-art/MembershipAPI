using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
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
        public async Task<User?> UploadProfilePhotoAsync(User user, IFormFile formFile)
        {

            var rootPath = Directory.GetCurrentDirectory();

            // Folder path
            var folderPath = Path.Combine(rootPath, "wwwroot", "Membership", "ProfilePics");

            // Create directory if it does not exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            //var allowedExtensions = new[] { ".jpg", ".jpeg", ".png",".Gif", ".Icon", ".tif", ".tiff", ".wmf" };
            //var ext = Path.GetExtension(formFile.FileName).ToLower();

            //if (!allowedExtensions.Contains(ext))
            //    return BadRequest("Invalid file type");

            if (System.IO.File.Exists(user.FilePath))
            {
                System.IO.File.Delete(user.FilePath);
            }

            var filePath = Path.Combine(folderPath, $"{user.Id}_{formFile.FileName}");

            // Save file in project solution
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }

            user.FilePath = filePath;
            _dbSet.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}
