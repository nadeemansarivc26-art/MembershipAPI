using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Membership.Infrastructure.Repositories
{
    public class LoginRepository : Repository<User>, ILoginRepository
    {        
        public LoginRepository(AppDbContext context):base(context)
        {
            
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
        }       
    }
}
