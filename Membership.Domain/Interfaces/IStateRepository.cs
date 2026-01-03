using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Interfaces
{
    public interface IStateRepository : IRepository<States>
    {
        Task<IEnumerable<States>> GetStatesByCountryIdAsync(int id);
        Task<States> GetStateByIdAsync(int id);
    }
}
