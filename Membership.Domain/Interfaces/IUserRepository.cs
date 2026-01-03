using Membership.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Membership.Domain.Interfaces
{
    public interface IUserRepository : IUserLookupRepository, IRepository<User>
    {
        Task<User> CreateUserAsync(User user);
        Task<User?> GetUserByVerificationCodeAsync(string email, string verificationCode);        
        Task UpdateUserAsync(User user);
        Task<User?> UploadProfilePhotoAsync(User user, IFormFile formFile);
    }
}
