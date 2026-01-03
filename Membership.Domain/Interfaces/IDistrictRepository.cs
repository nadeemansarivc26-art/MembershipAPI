using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Interfaces
{
    public interface IDistrictRepository : IRepository<Districts>
    {
        Task<IEnumerable<Districts>> GetDistrictsByStateIdAsync(int id);
        Task<Districts?> GetDistrictByIdAsync(int id);
    }

}
