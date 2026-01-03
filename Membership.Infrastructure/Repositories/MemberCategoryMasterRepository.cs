using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Repositories
{
    public class MemberCategoryMasterRepository : Repository<MemberCategoryMaster>, IMemberCategoryRepository
    {
        public MemberCategoryMasterRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<MemberCategoryMaster>> GetAllMemberCategoriesAsync()
        {
            return await _context.MemberCategoryMaster.ToListAsync();

        }
        public async Task<IEnumerable<OccupationMaster>> GetAllOccupationMasterAsync()
        {
            return await _context.OccupationMaster.ToListAsync();

        }
    }
}

