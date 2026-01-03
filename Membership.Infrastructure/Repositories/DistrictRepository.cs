using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Repositories
{
    public class DistrictRepository : Repository<Districts>, IDistrictRepository
    {
        public DistrictRepository(AppDbContext context) : base(context)
        {

        }

        public async Task<Districts?> GetDistrictByIdAsync(int id)
        {
            return await _context.Districts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Districts>> GetDistrictsByStateIdAsync(int stateId)
        {
            return await _context.Districts.Where(x => x.StateId == stateId).ToListAsync();
        }
    }
}
