using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Repositories
{
    public class StateRepository : Repository<States>, IStateRepository
    {
        public StateRepository(AppDbContext context) : base(context)
        {

        }
        public async Task<IEnumerable<States>> GetStatesByCountryIdAsync(int countryId)
        {
            return await _context.States.Where(x => x.CountryId == countryId).ToListAsync();
        }
        public async Task<States?> GetStateByIdAsync(int id)
        {
            return await _context.States.FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}
