using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Repositories
{
    public class CountryRepository : Repository<Countries>, ICountryRepository
    {
        public CountryRepository(AppDbContext context) : base(context)
        {
          
        }
        public async Task<Countries?> GetCountryByIdAsync(int id)
        {
            return await _context.Countries.FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}
