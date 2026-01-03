using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Interfaces
{
    public interface IMemberCategoryRepository
    {
        Task<IEnumerable<MemberCategoryMaster>> GetAllMemberCategoriesAsync();
        Task<IEnumerable<OccupationMaster>> GetAllOccupationMasterAsync();
    }
}
